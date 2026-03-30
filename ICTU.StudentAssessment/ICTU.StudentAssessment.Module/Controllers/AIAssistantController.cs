using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using ICTU.StudentAssessment.Module.BusinessObjects;
using ICTU.StudentAssessment.Module.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ICTU.StudentAssessment.Module.Controllers
{
    /// <summary>
    /// Controller AI hỗ trợ tạo câu hỏi và phân tích kết quả (EF Core version).
    /// </summary>
    public class AIAssistantController : ObjectViewController<DetailView, Assessment>
    {
        private SimpleAction _generateQuestionsAction;
        private SimpleAction _analyzeResultsAction;

        public AIAssistantController()
        {
            _generateQuestionsAction = new SimpleAction(this, "AIGenerateQuestions", "AIAssistant")
            {
                Caption = "🤖 AI: Tạo câu hỏi",
                ToolTip = "Sử dụng AI để đề xuất câu hỏi cho bài kiểm tra này",
                ImageName = "ModelEditor_GenerateContent"
            };
            _generateQuestionsAction.Execute += GenerateQuestionsAction_Execute;

            _analyzeResultsAction = new SimpleAction(this, "AIAnalyzeResults", "AIAssistant")
            {
                Caption = "📊 AI: Phân tích kết quả",
                ToolTip = "Sử dụng AI để phân tích kết quả lớp học",
                ImageName = "BO_Report"
            };
            _analyzeResultsAction.Execute += AnalyzeResultsAction_Execute;
        }

        protected override void OnActivated()
        {
            base.OnActivated();
            View.CurrentObjectChanged += (s, e) =>
            {
                var assessment = ViewCurrentObject;
                _analyzeResultsAction.Enabled.SetItemValue("HasResults",
                    assessment?.AssessmentResults?.Count > 0);
            };
        }

        private async void GenerateQuestionsAction_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            var assessment = ViewCurrentObject;
            if (assessment?.Course == null)
                throw new UserFriendlyException("Vui lòng chọn học phần trước khi tạo câu hỏi.");

            // ── Loading state: disable button & show spinner ──────────────────
            _generateQuestionsAction.Enabled.SetItemValue("Processing", false);
            _generateQuestionsAction.Caption = "⏳ AI đang xử lý...";
            var sw = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                var aiService = Application.ServiceProvider.GetRequiredService<IAIAgentService>();
                var suggestions = await aiService.GenerateQuestionsAsync(
                    courseName: assessment.Course.CourseName,
                    courseDescription: assessment.Course.Description ?? "",
                    topic: assessment.Description ?? assessment.Title,
                    difficulty: DifficultyLevel.Medium,
                    questionType: QuestionType.MultipleChoice,
                    count: 5
                );

                int addedCount = 0;
                foreach (var suggestion in suggestions)
                {
                    var question = ObjectSpace.CreateObject<QuestionBank>();
                    question.LecturerId  = assessment.LecturerId;
                    question.CourseId    = assessment.CourseId;
                    question.QuestionText = suggestion.QuestionText;
                    question.QuestionType = suggestion.QuestionType;
                    question.OptionsJson  = suggestion.OptionsJson;
                    question.CorrectAnswer = suggestion.CorrectAnswer;
                    question.Explanation  = suggestion.Explanation;
                    question.Difficulty   = suggestion.Difficulty;
                    question.Topic        = assessment.Description ?? assessment.Title;
                    question.IsAIGenerated = true;

                    var aq = ObjectSpace.CreateObject<AssessmentQuestion>();
                    aq.AssessmentId   = assessment.ID;
                    aq.QuestionBankId = question.ID;
                    aq.OrderIndex     = assessment.AssessmentQuestions.Count + 1;
                    aq.Points         = 1.0f;

                    addedCount++;
                }

                ObjectSpace.CommitChanges();
                View.ObjectSpace.Refresh();

                sw.Stop();
                // ── Success toast ─────────────────────────────────────────────
                Application.ShowViewStrategy.ShowMessage(
                    $"✅ AI tạo xong {addedCount} câu hỏi ({sw.Elapsed.Seconds}s).",
                    InformationType.Success, 4000);
            }
            catch (Exception ex)
            {
                Application.ShowViewStrategy.ShowMessage(
                    $"❌ Lỗi AI: {ex.Message}", InformationType.Error, 5000);
            }
            finally
            {
                // ── Restore button ────────────────────────────────────────────
                _generateQuestionsAction.Enabled.SetItemValue("Processing", true);
                _generateQuestionsAction.Caption = "🤖 AI: Tạo câu hỏi";
            }
        }

        private async void AnalyzeResultsAction_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            var assessment = ViewCurrentObject;
            if (assessment?.AssessmentResults == null || assessment.AssessmentResults.Count == 0)
            {
                throw new UserFriendlyException("Chưa có kết quả để phân tích.");
            }

            try
            {
                var aiService = Application.ServiceProvider.GetRequiredService<IAIAgentService>();
                var results = assessment.AssessmentResults.ToList();
                var analysis = await aiService.AnalyzePerformanceAsync(
                    assessment.Title, assessment.Course.CourseName, results);
                Application.ShowViewStrategy.ShowMessage(analysis);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException($"Lỗi khi phân tích bằng AI: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Controller AI hỗ trợ chấm bài tự luận (EF Core version).
    /// </summary>
    public class AIFeedbackController : ObjectViewController<DetailView, AssessmentResult>
    {
        private SimpleAction _generateFeedbackAction;

        public AIFeedbackController()
        {
            _generateFeedbackAction = new SimpleAction(this, "AIGenerateFeedback", "AIAssistant")
            {
                Caption = "🤖 AI: Tạo nhận xét",
                ToolTip = "Sử dụng AI để tạo nhận xét cho bài làm của sinh viên",
                ImageName = "ModelEditor_GenerateContent"
            };
            _generateFeedbackAction.Execute += GenerateFeedbackAction_Execute;
        }

        private async void GenerateFeedbackAction_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            var result = ViewCurrentObject;
            if (result?.Assessment == null || result?.Student == null)
            {
                throw new UserFriendlyException("Thiếu thông tin bài kiểm tra hoặc sinh viên.");
            }

            try
            {
                var aiService = Application.ServiceProvider.GetRequiredService<IAIAgentService>();
                var feedback = await aiService.GenerateFeedbackAsync(
                    assessmentTitle: result.Assessment.Title,
                    courseName: result.Assessment.Course?.CourseName ?? "",
                    studentName: result.Student.FullName,
                    score: result.Score,
                    maxScore: result.Assessment.MaxScore,
                    answersJson: result.AnswersJson ?? "",
                    assessmentType: result.Assessment.AssessmentType
                );

                result.AIFeedback = feedback;
                result.IsAIFeedbackApproved = false;
                ObjectSpace.CommitChanges();
                Application.ShowViewStrategy.ShowMessage(
                    "AI đã tạo nhận xét. Vui lòng xem xét và phê duyệt.");
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException($"Lỗi khi tạo nhận xét bằng AI: {ex.Message}");
            }
        }
    }
}
