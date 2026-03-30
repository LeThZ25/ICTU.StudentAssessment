using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using ICTU.StudentAssessment.Module.BusinessObjects;
using ICTU.StudentAssessment.Module.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ICTU.StudentAssessment.Module.Controllers
{
    /// <summary>
    /// TASK 2 — Đưa AI ra ngoài ánh sáng:
    /// Thêm nút "✨ AI: Tạo câu hỏi" vào QuestionBank_ListView.
    /// Khi bấm → AI tạo câu hỏi cho học phần đang lọc → đổ data vào lưới ngay.
    /// </summary>
    public class QuestionBankAIController : ObjectViewController<ListView, QuestionBank>
    {
        private SimpleAction _aiGenerateAction = null!;

        protected override void OnFrameAssigned()
        {
            base.OnFrameAssigned();

            _aiGenerateAction = new SimpleAction(this, "QuestionBankAIGenerate", "View")
            {
                Caption  = "✨ AI Tạo câu hỏi",
                ToolTip  = "Dùng Gemini AI để tự động tạo câu hỏi cho học phần",
                ImageName = "ModelEditor_GenerateContent"
            };
            _aiGenerateAction.Execute += AIGenerateAction_Execute;
        }

        private async void AIGenerateAction_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            // Detect which course to generate for (from the current user/filter context)
            using var os = Application.CreateObjectSpace(typeof(Course));
            var courses  = os.GetObjects<Course>().Take(1).ToList();
            var course   = courses.FirstOrDefault();

            if (course == null)
            {
                Application.ShowViewStrategy.ShowMessage(
                    "Chưa có học phần nào. Vui lòng tạo học phần trước.",
                    InformationType.Warning, 4000);
                return;
            }

            // Loading state
            _aiGenerateAction.Enabled.SetItemValue("Processing", false);
            _aiGenerateAction.Caption = "⏳ AI đang tạo...";

            try
            {
                var aiService = Application.ServiceProvider.GetRequiredService<IAIAgentService>();
                var questions = await aiService.GenerateQuestionsAsync(
                    courseName:        course.CourseName,
                    courseDescription: course.Description ?? "",
                    topic:             course.CourseName,
                    difficulty:        DifficultyLevel.Medium,
                    questionType:      QuestionType.MultipleChoice,
                    count:             5);

                // Persist to DB
                using var saveOs = Application.CreateObjectSpace(typeof(QuestionBank));
                int count = 0;
                foreach (var q in questions)
                {
                    var qb = saveOs.CreateObject<QuestionBank>();
                    qb.CourseId      = course.ID;
                    qb.QuestionText  = q.QuestionText;
                    qb.QuestionType  = q.QuestionType;
                    qb.OptionsJson   = q.OptionsJson;
                    qb.CorrectAnswer = q.CorrectAnswer;
                    qb.Explanation   = q.Explanation;
                    qb.Difficulty    = q.Difficulty;
                    qb.IsAIGenerated = true;
                    count++;
                }
                saveOs.CommitChanges();

                // ✅ Refresh the list so questions appear immediately
                ObjectSpace.Refresh();
                View.CollectionSource.Reload();

                Application.ShowViewStrategy.ShowMessage(
                    $"✅ AI đã tạo {count} câu hỏi cho «{course.CourseName}» — dữ liệu đã được cập nhật!",
                    InformationType.Success, 5000);
            }
            catch (Exception ex)
            {
                Application.ShowViewStrategy.ShowMessage(
                    $"❌ Lỗi AI: {ex.Message}", InformationType.Error, 6000);
            }
            finally
            {
                _aiGenerateAction.Enabled.SetItemValue("Processing", true);
                _aiGenerateAction.Caption = "✨ AI Tạo câu hỏi";
            }
        }
    }
}
