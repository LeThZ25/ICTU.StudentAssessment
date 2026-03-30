using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using Microsoft.Extensions.DependencyInjection;
using ICTU.StudentAssessment.Module.BusinessObjects;
using ICTU.StudentAssessment.Module.Services;

namespace ICTU.StudentAssessment.Module.Controllers
{
    public class AutoGenerateExamController : ViewController<DetailView>
    {
        private readonly SimpleAction _autoGenerateExamAction;

        public AutoGenerateExamController()
        {
            TargetObjectType = typeof(Course);

            _autoGenerateExamAction = new SimpleAction(this, "AutoGenerateExamAction", PredefinedCategory.Edit)
            {
                Caption = "🚀 Sinh Nhanh Bài Thi AI",
                ImageName = "BO_Note",
                ConfirmationMessage = "Tính năng này sẽ tự động gọi AI Gemini để phân tích Môn học và sinh ra 5 câu hỏi ngẫu nhiên lập tức. Bạn đã sẵn sàng chưa?",
                ToolTip = "Fast-track workflow: Chờ 10-15s để AI tạo bài thi tự động hoàn chỉnh."
            };
            _autoGenerateExamAction.Execute += AutoGenerateExamAction_Execute;
        }

        private async void AutoGenerateExamAction_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            var course = (Course)e.CurrentObject;
            
            // Lọc giảng viên (nếu có context) hoặc để trống.
            Guid currentLecturerId = default;
            var currentUserStr = SecuritySystem.CurrentUserName?.ToLower() ?? "";
            var lecturer = ObjectSpace.FirstOrDefault<Lecturer>(l => l.Email != null && l.Email.ToLower() == currentUserStr);
            if (lecturer != null) currentLecturerId = lecturer.ID;

            Application.ShowViewStrategy.ShowMessage("Đang gọi AI Gemini. Vui lòng chờ trong giây lát...", InformationType.Info);

            try
            {
                var aiService = Application.ServiceProvider.GetRequiredService<IAIAgentService>();
                
                // 1. Gọi Gemini sinh 5 câu hỏi nhanh (Tránh dính 429 quá nhanh thì gọi ít thôi)
                var generatedItems = await aiService.GenerateQuestionsAsync(
                    courseName: course.CourseName,
                    courseDescription: course.Description ?? "Không có mô tả",
                    topic: "Tự động phân bổ kiến thức",
                    difficulty: DifficultyLevel.Medium,
                    questionType: QuestionType.MultipleChoice,
                    count: 5
                );

                if (generatedItems == null || !generatedItems.Any())
                {
                    Application.ShowViewStrategy.ShowMessage("AI chưa trả về được dữ liệu hợp lệ. Xin thử lại.", InformationType.Warning);
                    return;
                }

                // 2. Tạo một Bài Đánh Giá (Assessment) mới tinh
                var newAssessment = ObjectSpace.CreateObject<Assessment>();
                newAssessment.Title = $"Bài Thi Sinh Trắc (AI) - {course.CourseName} - {DateTime.Now:dd/MM/yyyy}";
                newAssessment.Course = course;
                if (lecturer != null) newAssessment.Lecturer = lecturer;
                newAssessment.AssessmentType = AssessmentType.Quiz;
                newAssessment.Status = AssessmentStatus.Draft;
                newAssessment.MaxScore = 10;
                newAssessment.PassingScore = 5;
                newAssessment.DurationMinutes = 15;
                newAssessment.TotalQuestions = generatedItems.Count;

                // 3. Mapping từng câu hỏi AI vào Hệ thống Ngân hàng + Gắn vào Đề
                int order = 1;
                foreach (var q in generatedItems)
                {
                    var questionBankObj = ObjectSpace.CreateObject<QuestionBank>();
                    questionBankObj.Course = course;
                    if (lecturer != null) questionBankObj.Lecturer = lecturer;
                    questionBankObj.QuestionText = q.QuestionText;
                    questionBankObj.IsAIGenerated = true;
                    questionBankObj.QuestionType = QuestionType.MultipleChoice;
                    questionBankObj.OptionsJson = q.OptionsJson;
                    questionBankObj.Explanation = q.Explanation;
                    questionBankObj.CorrectAnswer = q.CorrectAnswer;
                    questionBankObj.Topic = $"Auto-gen: {course.CourseName}";

                    var assessmentQuestion = ObjectSpace.CreateObject<AssessmentQuestion>();
                    assessmentQuestion.Assessment = newAssessment;
                    assessmentQuestion.QuestionBank = questionBankObj;
                    assessmentQuestion.OrderIndex = order++;
                    assessmentQuestion.Points = (float)Math.Round(10.0 / generatedItems.Count, 2);
                }

                ObjectSpace.CommitChanges();

                // 4. Redirect ngay lập tức sang màn hình bài thi vừa tạo!
                var newOs = Application.CreateObjectSpace(typeof(Assessment));
                var assessmentInNewOs = newOs.GetObject(newAssessment);
                var detailView = Application.CreateDetailView(newOs, assessmentInNewOs);
                e.ShowViewParameters.CreatedView = detailView;
                e.ShowViewParameters.TargetWindow = TargetWindow.NewWindow;

                Application.ShowViewStrategy.ShowMessage("✅ Quá trình tự động hóa đã thành công! Bài thi của bạn đã sẵn sàng.", InformationType.Success);
            }
            catch (DevExpress.ExpressApp.UserFriendlyException)
            {
                throw; // Buble up thân thiện
            }
            catch (Exception ex)
            {
                Application.ShowViewStrategy.ShowMessage($"Lỗi hệ thống: {ex.Message}", InformationType.Error);
            }
        }
    }
}
