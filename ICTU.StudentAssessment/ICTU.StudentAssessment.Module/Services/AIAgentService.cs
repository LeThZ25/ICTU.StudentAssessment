using ICTU.StudentAssessment.Module.BusinessObjects;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Google;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.Text;
using System.Text.Json;

namespace ICTU.StudentAssessment.Module.Services
{
    /// <summary>
    /// Dịch vụ AI Agent sử dụng Microsoft Semantic Kernel.
    /// Provides AI capabilities: question generation, feedback, analytics.
    /// </summary>
    public class AIAgentService : IAIAgentService
    {
        private readonly Kernel _kernel;
        private readonly IChatCompletionService _geminiService;
        private readonly IChatCompletionService _groqService;
        private readonly ILogger<AIAgentService> _logger;

        public AIAgentService(IConfiguration configuration, ILogger<AIAgentService> logger)
        {
            _logger = logger;

            // 1. Cấu hình Gemini
            var geminiApiKey = configuration["AI:ApiKey"];
            var geminiModelId = configuration["AI:ModelId"] ?? "gemini-2.0-flash";

            // 2. Cấu hình Groq (Mới)
            var groqApiKey = configuration["AI:Groq:ApiKey"];
            var groqModelId = configuration["AI:Groq:ModelId"] ?? "llama-3.3-70b-versatile";
            var groqEndpoint = configuration["AI:Groq:Endpoint"] ?? "https://api.groq.com/openai/v1";

            var builder = Kernel.CreateBuilder();

            // Đăng ký Gemini
            if (!string.IsNullOrEmpty(geminiApiKey))
            {
                #pragma warning disable SKEXP0070
                builder.AddGoogleAIGeminiChatCompletion(
                    modelId: geminiModelId,
                    apiKey: geminiApiKey,
                    serviceId: "Gemini");
                #pragma warning restore SKEXP0070
            }

            // Đăng ký Groq (thông qua OpenAI connector)
            if (!string.IsNullOrEmpty(groqApiKey) && !groqApiKey.Contains("VUI_LONG_DIEN"))
            {
                var groqHttpClient = new HttpClient { BaseAddress = new Uri(groqEndpoint) };
                builder.AddOpenAIChatCompletion(
                    modelId: groqModelId,
                    apiKey: groqApiKey,
                    httpClient: groqHttpClient,
                    serviceId: "Groq");
            }

            _kernel = builder.Build();
            
            // Lấy service theo ID
            _geminiService = _kernel.GetRequiredService<IChatCompletionService>("Gemini");
            try { _groqService = _kernel.GetRequiredService<IChatCompletionService>("Groq"); } 
            catch { _logger.LogWarning("Groq AI service chưa được cấu hình hoàn chỉnh."); }
        }

        // ── Hybrid Retry helper — Thử Gemini, nếu 429 thì nhảy sang Groq ngay ────────────
        private async Task<string> InvokeWithRetryAsync(ChatHistory chat, int maxRetries = 2)
        {
            // Thử bằng Gemini trước
            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    var response = await _geminiService.GetChatMessageContentAsync(chat);
                    return response.Content ?? "";
                }
                catch (Exception ex) when (ex.Message.Contains("429") || ex.Message.Contains("Too Many"))
                {
                    _logger.LogWarning("Gemini đang quá tải (429).");

                    // Nếu có Groq thì "nhảy" sang luôn, không bắt người dùng chờ
                    if (_groqService != null)
                    {
                        _logger.LogInformation("🚀 Đang chuyển hướng sang Groq AI để xử lý ngay lập tức...");
                        try
                        {
                            var groqResponse = await _groqService.GetChatMessageContentAsync(chat);
                            return groqResponse.Content ?? "";
                        }
                        catch (Exception groqEx)
                        {
                            _logger.LogError("Groq cũng gặp lỗi: {msg}", groqEx.Message);
                        }
                    }

                    if (attempt == maxRetries)
                        throw new DevExpress.ExpressApp.UserFriendlyException("🤖 Cả Gemini và Groq đều đang bận. Thầy/Cô vui lòng thử lại sau 1 phút nhé!");

                    var waitSeconds = attempt * 10; 
                    _logger.LogWarning("Đang thử lại Gemini sau {sec}s...", waitSeconds);
                    await Task.Delay(TimeSpan.FromSeconds(waitSeconds));
                }
            }
            return "";
        }

        #region Question Generation

        /// <summary>
        /// Generate exam questions using AI based on course and topic information.
        /// </summary>
        public async Task<List<QuestionSuggestion>> GenerateQuestionsAsync(
            string courseName,
            string courseDescription,
            string topic,
            DifficultyLevel difficulty,
            QuestionType questionType,
            int count = 5)
        {
            var difficultyVn = difficulty switch
            {
                DifficultyLevel.Easy => "dễ",
                DifficultyLevel.Medium => "trung bình",
                DifficultyLevel.Hard => "khó",
                DifficultyLevel.VeryHard => "rất khó",
                _ => "trung bình"
            };

            var questionTypeVn = questionType switch
            {
                QuestionType.MultipleChoice => "trắc nghiệm (4 đáp án A, B, C, D)",
                QuestionType.TrueFalse => "đúng/sai",
                QuestionType.ShortAnswer => "trả lời ngắn",
                QuestionType.Essay => "tự luận",
                QuestionType.FillInTheBlank => "điền vào chỗ trống",
                QuestionType.Coding => "bài tập lập trình",
                _ => "trắc nghiệm"
            };

            var prompt = $@"Bạn là một giảng viên đại học chuyên ngành Công nghệ thông tin tại trường Đại học CNTT&TT (ICTU).
Hãy tạo {count} câu hỏi {questionTypeVn} cho môn học ""{courseName}"".

Mô tả môn học: {courseDescription}
Chủ đề: {topic}
Mức độ: {difficultyVn}

Yêu cầu:
- Câu hỏi phải rõ ràng, chính xác, phù hợp với trình độ đại học
- Nội dung liên quan đến chủ đề đã cho
- Mỗi câu hỏi phải có đáp án đúng và giải thích
{(questionType == QuestionType.MultipleChoice ? "- Mỗi câu hỏi có 4 đáp án A, B, C, D" : "")}

Trả lời dưới dạng JSON array với format sau:
[
  {{
    ""questionText"": ""Nội dung câu hỏi"",
    ""options"": [""A. ...'', ""B. ..."", ""C. ..."", ""D. ...""],
    ""correctAnswer"": ""A"",
    ""explanation"": ""Giải thích đáp án đúng"",
    ""difficulty"": ""{difficulty}""
  }}
]

CHỈ trả về JSON, không thêm giải thích gì khác.";

            try
            {
                var chatHistory = new ChatHistory();
                chatHistory.AddSystemMessage(
                    "Bạn là trợ lý AI chuyên tạo câu hỏi kiểm tra cho giảng viên đại học. " +
                    "Luôn trả lời bằng tiếng Việt và format JSON chính xác.");
                chatHistory.AddUserMessage(prompt);

                var responseText = await InvokeWithRetryAsync(chatHistory);

                // Extract JSON from response (handle markdown code blocks)
                responseText = ExtractJson(responseText);

                var suggestions = JsonSerializer.Deserialize<List<QuestionSuggestionDto>>(
                    responseText,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                return suggestions?.Select(s => new QuestionSuggestion
                {
                    QuestionText = s.QuestionText ?? "",
                    QuestionType = questionType,
                    OptionsJson = s.Options != null
                        ? JsonSerializer.Serialize(s.Options)
                        : "[]",
                    CorrectAnswer = s.CorrectAnswer ?? "",
                    Explanation = s.Explanation ?? "",
                    Difficulty = difficulty
				}).ToList() ?? new List<QuestionSuggestion>();
			}
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating questions with AI");
                throw new InvalidOperationException(
                    $"Không thể tạo câu hỏi bằng AI: {ex.Message}", ex);
            }
        }

        #endregion

        #region Feedback Generation

        /// <summary>
        /// Generate AI feedback for a student's assessment result.
        /// </summary>
        public async Task<string> GenerateFeedbackAsync(
            string assessmentTitle,
            string courseName,
            string studentName,
            float score,
            float maxScore,
            string answersJson,
            AssessmentType assessmentType)
        {
            var percentage = maxScore > 0 ? (score / maxScore) * 100 : 0;
            var classification = AutoGradeService.ClassifyGrade(score, maxScore);

            var prompt = $@"Bạn là một giảng viên đại học tại ICTU. Hãy viết nhận xét chi tiết cho sinh viên.

Thông tin:
- Sinh viên: {studentName}
- Môn học: {courseName}
- Bài kiểm tra: {assessmentTitle}
- Loại: {assessmentType}
- Điểm: {score}/{maxScore} ({percentage:F1}%)
- Xếp loại: {classification}

{(string.IsNullOrEmpty(answersJson) ? "" : $"Câu trả lời của sinh viên (JSON): {answersJson}")}

Yêu cầu nhận xét:
1. Đánh giá tổng quan kết quả
2. Điểm mạnh của sinh viên
3. Điểm cần cải thiện
4. Lời khuyên cụ thể để cải thiện
5. Khuyến khích động viên

Viết bằng tiếng Việt, tông giọng thân thiện nhưng chuyên nghiệp.";

            try
            {
                var chatHistory = new ChatHistory();
                chatHistory.AddSystemMessage(
                    "Bạn là trợ lý AI hỗ trợ giảng viên viết nhận xét đánh giá sinh viên. " +
                    "Nhận xét cần mang tính xây dựng và khuyến khích.");
                chatHistory.AddUserMessage(prompt);

                var responseText2 = await InvokeWithRetryAsync(chatHistory);
                return responseText2 ?? "Không thể tạo nhận xét.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating feedback with AI");
                throw new InvalidOperationException(
                    $"Không thể tạo nhận xét bằng AI: {ex.Message}", ex);
            }
        }

        #endregion

        #region Performance Analysis

        /// <summary>
        /// Analyze class performance for an assessment using AI.
        /// </summary>
        public async Task<string> AnalyzePerformanceAsync(
            string assessmentTitle,
            string courseName,
            List<AssessmentResult> results)
        {
            if (results == null || results.Count == 0)
                return "Không có dữ liệu để phân tích.";

            // Build statistics
            var scores = results.Select(r => r.Score).ToList();
            var stats = new StringBuilder();
            stats.AppendLine($"Bài kiểm tra: {assessmentTitle}");
            stats.AppendLine($"Môn học: {courseName}");
            stats.AppendLine($"Số sinh viên: {results.Count}");
            stats.AppendLine($"Điểm cao nhất: {scores.Max():F2}");
            stats.AppendLine($"Điểm thấp nhất: {scores.Min():F2}");
            stats.AppendLine($"Điểm trung bình: {scores.Average():F2}");
            stats.AppendLine($"Độ lệch chuẩn: {CalculateStdDev(scores):F2}");

            // Score distribution
            var maxScore = results.FirstOrDefault()?.Assessment?.MaxScore ?? 10;
            int excellent = scores.Count(s => s / maxScore >= 0.9f);
            int good = scores.Count(s => s / maxScore >= 0.7f && s / maxScore < 0.9f);
            int average = scores.Count(s => s / maxScore >= 0.5f && s / maxScore < 0.7f);
            int poor = scores.Count(s => s / maxScore < 0.5f);

            stats.AppendLine($"\nPhân bổ điểm:");
            stats.AppendLine($"- Giỏi/Xuất sắc (≥90%): {excellent} ({(float)excellent / results.Count * 100:F1}%)");
            stats.AppendLine($"- Khá (70-89%): {good} ({(float)good / results.Count * 100:F1}%)");
            stats.AppendLine($"- Trung bình (50-69%): {average} ({(float)average / results.Count * 100:F1}%)");
            stats.AppendLine($"- Yếu (<50%): {poor} ({(float)poor / results.Count * 100:F1}%)");

            var prompt = $@"Bạn là một chuyên gia phân tích giáo dục. Hãy phân tích kết quả kiểm tra sau:

{stats}

Yêu cầu phân tích:
1. Đánh giá tổng quan chất lượng lớp học
2. Nhận xét về phân bổ điểm
3. Xác định vấn đề tiềm ẩn (nếu có)
4. Đề xuất cải thiện phương pháp giảng dạy
5. Đề xuất cho bài kiểm tra tiếp theo

Viết bằng tiếng Việt, ngắn gọn và rõ ràng.";

            try
            {
                var chatHistory = new ChatHistory();
                chatHistory.AddSystemMessage(
                    "Bạn là trợ lý AI chuyên phân tích kết quả học tập sinh viên đại học.");
                chatHistory.AddUserMessage(prompt);

                var responseText2 = await InvokeWithRetryAsync(chatHistory);
                return responseText2 ?? "Không thể phân tích.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing performance with AI");
                throw new InvalidOperationException(
                    $"Không thể phân tích bằng AI: {ex.Message}", ex);
            }
        }

        #endregion

        #region Chat Assistant

        /// <summary>
        /// General AI chat for lecturers to ask questions about their data.
        /// </summary>
        public async Task<string> ChatAsync(string userMessage, string context = "")
        {
            var systemPrompt = @"Bạn là trợ lý AI cho giảng viên tại trường Đại học CNTT&TT (ICTU).
Bạn hỗ trợ giảng viên trong việc:
- Quản lý bài kiểm tra và đánh giá sinh viên
- Tạo câu hỏi kiểm tra
- Phân tích kết quả học tập
- Tư vấn phương pháp đánh giá
- Hỗ trợ mô hình đào tạo kết hợp (blended learning)

Trả lời bằng tiếng Việt, ngắn gọn và chuyên nghiệp.";

            if (!string.IsNullOrEmpty(context))
            {
                systemPrompt += $"\n\nNgữ cảnh hiện tại: {context}";
            }

            try
            {
                var chatHistory = new ChatHistory();
                chatHistory.AddSystemMessage(systemPrompt);
                chatHistory.AddUserMessage(userMessage);

                var responseText2 = await InvokeWithRetryAsync(chatHistory);
                return responseText2 ?? "Xin lỗi, tôi không thể trả lời câu hỏi này.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AI chat");
                return $"Lỗi: {ex.Message}";
            }
        }

        #endregion

        #region AI Trợ giảng — Student Q&A (Trụ cột 2 - Feature 1)

        /// <summary>
        /// Giải đáp thắc mắc của sinh viên về bài kiểm tra / nội dung môn học.
        /// </summary>
        public async Task<string> AnswerStudentQuestionAsync(
            string question,
            string courseContext,
            string assessmentContext)
        {
            var prompt = $@"Bạn là trợ lý AI hỗ trợ học tập cho sinh viên tại trường ICTU.

Môn học: {courseContext}
Bài kiểm tra: {assessmentContext}

Câu hỏi của sinh viên: {question}

Yêu cầu:
- Giải thích rõ ràng, dễ hiểu cho sinh viên đại học
- Có thể dùng ví dụ minh họa nếu cần
- Khuyến khích sinh viên tự nghiên cứu thêm
- Viết bằng tiếng Việt, thân thiện nhưng học thuật

Trả lời:";

            try
            {
                var chat = new ChatHistory();
                chat.AddSystemMessage("Bạn là trợ lý học tập AI thân thiện của trường ICTU, chuyên hỗ trợ sinh viên công nghệ thông tin.");
                chat.AddUserMessage(prompt);
                var responseText2 = await InvokeWithRetryAsync(chat);
                return responseText2 ?? "Xin lỗi, tôi không thể trả lời câu hỏi này.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AI tutoring");
                return $"Lỗi AI: {ex.Message}";
            }
        }

        #endregion

        #region AI Cảnh báo học vụ — At-Risk Detection (Trụ cột 2 - Feature 2)

        /// <summary>
        /// Phân tích danh sách kết quả và xác định sinh viên có nguy cơ rớt môn.
        /// </summary>
        public async Task<List<AtRiskStudent>> DetectAtRiskStudentsAsync(
            string assessmentTitle,
            float passingScore,
            List<AssessmentResult> results)
        {
            var belowPassing = results
                .Where(r => r.Score < passingScore)
                .OrderBy(r => r.Score)
                .ToList();

            if (!belowPassing.Any())
                return new List<AtRiskStudent>();

            var studentData = string.Join("\n", belowPassing.Select(r =>
                $"- {r.Student?.FullName ?? "N/A"} (Mã: {r.Student?.StudentCode ?? "N/A"}): {r.Score}/{r.Assessment?.MaxScore ?? 10} điểm"));

            var prompt = $@"Bạn là chuyên gia tư vấn học vụ tại ICTU. Phân tích kết quả sau và đưa ra cảnh báo.

Bài kiểm tra: {assessmentTitle}
Điểm đạt: {passingScore}

Sinh viên dưới mức đạt:
{studentData}

Với MỖI sinh viên, hãy cung cấp (dạng JSON array):
[
  {{
    ""studentName"": ""Tên SV"",
    ""riskReason"": ""Lý do nguy cơ (1-2 câu)"",
    ""recommendation"": ""Khuyến nghị cho giảng viên (1-2 câu)""
  }}
]

CHỈ trả về JSON, không giải thích thêm.";

            try
            {
                var chat = new ChatHistory();
                chat.AddSystemMessage("Bạn là AI phân tích học vụ, luôn trả lời bằng JSON hợp lệ.");
                chat.AddUserMessage(prompt);
                var responseText = await InvokeWithRetryAsync(chat);
                var json = ExtractJson(responseText ?? "[]");

                var dtos = System.Text.Json.JsonSerializer.Deserialize<List<AtRiskAnalysisDto>>(json,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                    ?? new List<AtRiskAnalysisDto>();

                return belowPassing.Select(r =>
                {
                    var name = r.Student?.FullName ?? "N/A";
                    var dto = dtos.FirstOrDefault(d => d.StudentName != null &&
                        name.Contains(d.StudentName, StringComparison.OrdinalIgnoreCase))
                        ?? new AtRiskAnalysisDto();
                    return new AtRiskStudent
                    {
                        StudentName  = name,
                        StudentCode  = r.Student?.StudentCode ?? "",
                        Score        = r.Score,
                        MaxScore     = r.Assessment?.MaxScore ?? 10,
                        RiskReason   = dto.RiskReason ?? "Điểm dưới mức đạt",
                        Recommendation = dto.Recommendation ?? "Cần hỗ trợ thêm"
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error detecting at-risk students");
                // Fallback: return basic list without AI analysis
                return belowPassing.Select(r => new AtRiskStudent
                {
                    StudentName    = r.Student?.FullName ?? "N/A",
                    StudentCode    = r.Student?.StudentCode ?? "",
                    Score          = r.Score,
                    MaxScore       = r.Assessment?.MaxScore ?? 10,
                    RiskReason     = "Điểm dưới mức đạt",
                    Recommendation = "Liên hệ sinh viên để hỗ trợ thêm"
                }).ToList();
            }
        }

        #endregion

        #region AI Tóm tắt — Class Summary (Trụ cột 2 - Feature 3)

        /// <summary>
        /// Tạo báo cáo tổng hợp bằng văn bản cho cả lớp cuối kỳ.
        /// </summary>
        public async Task<string> GenerateClassSummaryAsync(
            string assessmentTitle,
            string courseName,
            List<AssessmentResult> results)
        {
            if (!results.Any())
                return "Không có dữ liệu để tóm tắt.";

            var scores = results.Select(r => r.Score).ToList();
            var maxScore = results.First().Assessment?.MaxScore ?? 10;
            var passing  = results.Count(r => r.Score >= results.First().Assessment?.PassingScore);

            var stats = $@"Môn học: {courseName}
Bài kiểm tra: {assessmentTitle}
Số sinh viên thi: {results.Count}
Điểm trung bình: {scores.Average():F2}/{maxScore}
Điểm cao nhất: {scores.Max():F2} | Thấp nhất: {scores.Min():F2}
Tỉ lệ đạt: {passing}/{results.Count} ({(float)passing / results.Count * 100:F1}%)";

            var prompt = $@"Bạn là giảng viên ICTU cần viết báo cáo tổng kết kết quả thi cho Khoa/Bộ môn.

Dữ liệu:
{stats}

Hãy viết báo cáo tổng hợp bao gồm:
1. **Tóm tắt kết quả** (2-3 câu)
2. **Đánh giá chất lượng** (nhận xét về phân bố điểm)
3. **Điểm nổi bật** (tích cực và cần cải thiện)
4. **Kiến nghị** cho kỳ tiếp theo

Viết bằng tiếng Việt, chuyên nghiệp, phù hợp để gửi báo cáo chính thức.";

            try
            {
                var chat = new ChatHistory();
                chat.AddSystemMessage("Bạn là AI hỗ trợ viết báo cáo học vụ chuyên nghiệp.");
                chat.AddUserMessage(prompt);
                var responseText2 = await InvokeWithRetryAsync(chat);
                return responseText2 ?? "Không thể tạo tóm tắt.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating class summary");
                return $"Lỗi khi tạo tóm tắt: {ex.Message}";
            }
        }

        #endregion

        #region Helpers

        private static string ExtractJson(string text)
        {
            // Remove markdown code block markers
            text = text.Trim();
            if (text.StartsWith("```json"))
                text = text.Substring(7);
            else if (text.StartsWith("```"))
                text = text.Substring(3);

            if (text.EndsWith("```"))
                text = text.Substring(0, text.Length - 3);

            return text.Trim();
        }

        private static double CalculateStdDev(List<float> values)
        {
            if (values.Count <= 1) return 0;
            double avg = values.Average();
            double sumOfSquares = values.Sum(v => Math.Pow(v - avg, 2));
            return Math.Sqrt(sumOfSquares / (values.Count - 1));
        }

        #endregion
    }

    #region DTOs

    public class QuestionSuggestion
    {
        public string QuestionText { get; set; } = "";
        public QuestionType QuestionType { get; set; }
        public string OptionsJson { get; set; } = "[]";
        public string CorrectAnswer { get; set; } = "";
        public string Explanation { get; set; } = "";
        public DifficultyLevel Difficulty { get; set; }
    }

    /// <summary>
    /// DTO for deserializing AI response.
    /// </summary>
    internal class QuestionSuggestionDto
    {
        public string? QuestionText { get; set; }
        public List<string>? Options { get; set; }
        public string? CorrectAnswer { get; set; }
        public string? Explanation { get; set; }
        public string? Difficulty { get; set; }
    }

    internal class AtRiskAnalysisDto
    {
        public string? StudentName { get; set; }
        public string? RiskReason { get; set; }
        public string? Recommendation { get; set; }
    }

    #endregion
}
