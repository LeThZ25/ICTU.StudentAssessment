using ICTU.StudentAssessment.Module.BusinessObjects;

namespace ICTU.StudentAssessment.Module.Services
{
    /// <summary>
    /// Abstraction for all AI Agent capabilities.
    /// Inject this interface via DI so controllers are not coupled to a specific AI provider.
    /// </summary>
    public interface IAIAgentService
    {
        // ── Existing capabilities ──────────────────────────────────────────────
        Task<List<QuestionSuggestion>> GenerateQuestionsAsync(
            string courseName,
            string courseDescription,
            string topic,
            DifficultyLevel difficulty,
            QuestionType questionType,
            int count = 5);

        Task<string> GenerateFeedbackAsync(
            string assessmentTitle,
            string courseName,
            string studentName,
            float score,
            float maxScore,
            string answersJson,
            AssessmentType assessmentType);

        Task<string> AnalyzePerformanceAsync(
            string assessmentTitle,
            string courseName,
            List<AssessmentResult> results);

        Task<string> ChatAsync(string userMessage, string context = "");

        // ── New AI capabilities (Trụ cột 2) ───────────────────────────────────

        /// <summary>AI Trợ giảng: Giải đáp thắc mắc của sinh viên về bài kiểm tra.</summary>
        Task<string> AnswerStudentQuestionAsync(
            string question,
            string courseContext,
            string assessmentContext);

        /// <summary>AI Cảnh báo học vụ: Phát hiện sinh viên có nguy cơ rớt môn.</summary>
        Task<List<AtRiskStudent>> DetectAtRiskStudentsAsync(
            string assessmentTitle,
            float passingScore,
            List<AssessmentResult> results);

        /// <summary>AI Tóm tắt: Tạo báo cáo tổng hợp cả lớp dạng văn bản.</summary>
        Task<string> GenerateClassSummaryAsync(
            string assessmentTitle,
            string courseName,
            List<AssessmentResult> results);
    }
}
