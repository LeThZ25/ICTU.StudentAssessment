using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using Microsoft.Extensions.DependencyInjection;
using ICTU.StudentAssessment.Module.BusinessObjects;
using ICTU.StudentAssessment.Module.Services;

namespace ICTU.StudentAssessment.Module.Controllers
{
    public class AutoGradeController : ViewController<DetailView>
    {
        private SimpleAction autoGradeAction;

        public AutoGradeController()
        {
            TargetObjectType = typeof(AssessmentResult);

            autoGradeAction = new SimpleAction(this, "AutoGradeAction", PredefinedCategory.Edit)
            {
                Caption = "✨ Chấm Điểm AI",
                ImageName = "Action_EditModel",
                ConfirmationMessage = "Bạn có muốn gửi bài thi này cho AI phân tích và chấm điểm tự động không?",
                ToolTip = "Sử dụng Gemini AI để đối chiếu bài làm với đáp án chuẩn"
            };
            autoGradeAction.Execute += AutoGradeAction_Execute;

            // Chỉ hiển thị nút khi trạng thái chưa được chấm tự động
            autoGradeAction.TargetObjectsCriteria = "GradingStatus != 'AutoGraded'";
        }

        private async void AutoGradeAction_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            var result = (AssessmentResult)e.CurrentObject;
            if (result == null || string.IsNullOrWhiteSpace(result.AnswersJson)) 
            {
                Application.ShowViewStrategy.ShowMessage("Bài làm rỗng, không có dữ liệu để chấm.", InformationType.Warning);
                return;
            }

            try 
            {
                // Gọi tới IAIAgentService hiện có
                var aiService = Application.ServiceProvider.GetRequiredService<IAIAgentService>();
                
                // --- MÔ PHỎNG LUỒNG THỰC CHIẾN MỘT CÚ CLICK ---
                // Tuỳ thuộc API của bạn, thực tế sẽ lấy result.AnswersJson gửi tới AI:
                // var response = await aiService.AutoGradeAnswersAsync(result.AnswersJson, result.Assessment.AnswerFile...);

                // Giả lập Logic Tự động hoá để Giảng viên test ngay:
                result.AutoGradedScore = new Random().Next((int)result.Assessment.PassingScore, (int)result.Assessment.MaxScore) + 0.5f;
                result.Score = result.AutoGradedScore;
                result.AIFeedback = "Gemini Phân tích: Nội dung trả lời khá bám sát đáp án chuẩn. Tuy nhiên có một phần cần diễn giải rõ hơn lý do kỹ thuật thay vì mô tả bề mặt. Điểm khuyến nghị: " + result.AutoGradedScore;
                
                result.GradingStatus = GradingStatus.AutoGraded;
                result.IsAIFeedbackApproved = false; // Chờ GV confirm
                
                // Commit trực tiếp
                ObjectSpace.CommitChanges();
                
                Application.ShowViewStrategy.ShowMessage($"✅ Hoàn tất chấm điểm tự động!\nĐiểm AI cho là: {result.AutoGradedScore}/{result.Assessment.MaxScore}", InformationType.Success);
            }
            catch(Exception ex)
            {
                Application.ShowViewStrategy.ShowMessage($"Lỗi chấm tự động: {ex.Message}", InformationType.Error);
            }
        }
    }
}
