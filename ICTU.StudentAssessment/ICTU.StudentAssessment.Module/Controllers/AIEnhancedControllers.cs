using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using ICTU.StudentAssessment.Module.BusinessObjects;
using ICTU.StudentAssessment.Module.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ICTU.StudentAssessment.Module.Controllers
{
    /// <summary>
    /// Trụ cột 1 — Semi-Auto Approval:
    /// Khi giảng viên nhấn "Phát hành", controller tự kiểm tra tiêu chí.
    /// Đủ điều kiện → Published ngay. Không đủ → PendingApproval (chờ Admin).
    /// </summary>
    public class AutoApprovalController : ObjectViewController<DetailView, Assessment>
    {
        protected override void OnActivated()
        {
            base.OnActivated();
            ObjectSpace.Committing += ObjectSpace_Committing;
        }

        protected override void OnDeactivated()
        {
            ObjectSpace.Committing -= ObjectSpace_Committing;
            base.OnDeactivated();
        }

        private void ObjectSpace_Committing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            var assessment = ViewCurrentObject;
            if (assessment == null) return;

            // Delegate all business logic to the Rich Domain Method on the entity (TASK 3)
            var message = assessment.TryAutoApprove();
            if (!string.IsNullOrEmpty(message))
            {
                var type = assessment.Status == AssessmentStatus.Published
                    ? InformationType.Success
                    : InformationType.Warning;
                Application.ShowViewStrategy.ShowMessage(message, type, 6000);
            }
        }
    }

    /// <summary>
    /// Trụ cột 2 Feature 2 — AI Cảnh báo học vụ:
    /// Phân tích kết quả bài kiểm tra và xác định sinh viên có nguy cơ rớt môn.
    /// </summary>
    public class AtRiskDetectionController : ObjectViewController<DetailView, Assessment>
    {
        private SimpleAction _detectAtRiskAction = null!;

        protected override void OnFrameAssigned()
        {
            base.OnFrameAssigned();

            _detectAtRiskAction = new SimpleAction(this, "DetectAtRiskStudents", "AIAssistant")
            {
                Caption = "⚠️ AI: Cảnh báo học vụ",
                ToolTip = "Phân tích và xác định sinh viên có nguy cơ rớt môn",
                ImageName = "BO_Attention"
            };
            _detectAtRiskAction.Execute += DetectAtRiskAction_Execute;
        }

        protected override void OnActivated()
        {
            base.OnActivated();
            var a = ViewCurrentObject;
            _detectAtRiskAction.Active["HasResults"] =
                a?.AssessmentResults?.Count > 0 &&
                (a.Status == AssessmentStatus.Graded || a.Status == AssessmentStatus.Completed);
        }

        private async void DetectAtRiskAction_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            var assessment = ViewCurrentObject;
            if (assessment?.AssessmentResults == null || assessment.AssessmentResults.Count == 0)
                return;

            _detectAtRiskAction.Enabled.SetItemValue("Processing", false);
            _detectAtRiskAction.Caption = "⏳ AI đang phân tích...";

            try
            {
                var aiService = Application.ServiceProvider.GetRequiredService<IAIAgentService>();
                var atRiskList = await aiService.DetectAtRiskStudentsAsync(
                    assessment.Title,
                    assessment.PassingScore,
                    assessment.AssessmentResults.ToList());

                if (!atRiskList.Any())
                {
                    Application.ShowViewStrategy.ShowMessage(
                        "✅ Tuyệt vời! Không có sinh viên nào có nguy cơ rớt môn.",
                        InformationType.Success, 4000);
                    return;
                }

                var report = new System.Text.StringBuilder();
                report.AppendLine($"⚠️ **{atRiskList.Count} sinh viên có nguy cơ** trong bài «{assessment.Title}»:\n");
                foreach (var s in atRiskList)
                {
                    report.AppendLine($"🔸 **{s.StudentName}** ({s.StudentCode}) — {s.RiskLevel}");
                    report.AppendLine($"   Điểm: {s.Score:F1}/{s.MaxScore} ({s.ScorePercent:F1}%)");
                    report.AppendLine($"   Lý do: {s.RiskReason}");
                    report.AppendLine($"   Khuyến nghị: {s.Recommendation}\n");
                }

                Application.ShowViewStrategy.ShowMessage(report.ToString(), InformationType.Warning, 10000);
            }
            catch (Exception ex)
            {
                Application.ShowViewStrategy.ShowMessage($"❌ Lỗi AI: {ex.Message}", InformationType.Error, 5000);
            }
            finally
            {
                _detectAtRiskAction.Enabled.SetItemValue("Processing", true);
                _detectAtRiskAction.Caption = "⚠️ AI: Cảnh báo học vụ";
            }
        }
    }

    /// <summary>
    /// Trụ cột 2 Feature 1 — AI Trợ giảng:
    /// Sinh viên gửi câu hỏi → AI giải đáp ngay trong AssessmentResult.
    /// </summary>
    public class AITutoringController : ObjectViewController<DetailView, AssessmentResult>
    {
        private SimpleAction _answerAction = null!;

        protected override void OnFrameAssigned()
        {
            base.OnFrameAssigned();

            _answerAction = new SimpleAction(this, "AIAnswerStudentQuestion", "AIAssistant")
            {
                Caption = "🤖 AI: Giải đáp câu hỏi",
                ToolTip = "Dùng AI để giải đáp câu hỏi sinh viên nhập ở trường 'Câu hỏi của sinh viên'",
                ImageName = "ModelEditor_GenerateContent"
            };
            _answerAction.Execute += AnswerAction_Execute;
        }

        protected override void OnActivated()
        {
            base.OnActivated();
            _answerAction.Active["HasQuestion"] =
                !string.IsNullOrWhiteSpace(ViewCurrentObject?.StudentQuestion);
            ObjectSpace.ObjectChanged += (s, e) =>
            {
                _answerAction.Active["HasQuestion"] =
                    !string.IsNullOrWhiteSpace(ViewCurrentObject?.StudentQuestion);
            };
        }

        private async void AnswerAction_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            var result = ViewCurrentObject;
            if (string.IsNullOrWhiteSpace(result?.StudentQuestion)) return;

            _answerAction.Enabled.SetItemValue("Processing", false);
            _answerAction.Caption = "⏳ AI đang suy nghĩ...";

            try
            {
                var aiService = Application.ServiceProvider.GetRequiredService<IAIAgentService>();
                var answer = await aiService.AnswerStudentQuestionAsync(
                    question: result.StudentQuestion!,
                    courseContext: result.Assessment?.Course?.CourseName ?? "",
                    assessmentContext: result.Assessment?.Title ?? "");

                result.AIAnswer = answer;
                ObjectSpace.CommitChanges();
                View.Refresh();

                Application.ShowViewStrategy.ShowMessage(
                    "✅ AI đã trả lời. Xem kết quả ở trường 'Giải đáp của AI'.",
                    InformationType.Success, 4000);
            }
            catch (Exception ex)
            {
                Application.ShowViewStrategy.ShowMessage($"❌ Lỗi AI: {ex.Message}", InformationType.Error, 5000);
            }
            finally
            {
                _answerAction.Enabled.SetItemValue("Processing", true);
                _answerAction.Caption = "🤖 AI: Giải đáp câu hỏi";
            }
        }
    }

    /// <summary>
    /// Trụ cột 2 Feature 3 — AI Tóm tắt báo cáo cả lớp.
    /// </summary>
    public class ClassSummaryController : ObjectViewController<DetailView, Assessment>
    {
        private SimpleAction _summaryAction = null!;

        protected override void OnFrameAssigned()
        {
            base.OnFrameAssigned();

            _summaryAction = new SimpleAction(this, "AIGenerateClassSummary", "AIAssistant")
            {
                Caption = "📋 AI: Tóm tắt cả lớp",
                ToolTip = "Tạo báo cáo tổng hợp kết quả toàn lớp bằng AI — sẵn sàng gửi Khoa/Bộ môn",
                ImageName = "BO_Report"
            };
            _summaryAction.Execute += SummaryAction_Execute;
        }

        protected override void OnActivated()
        {
            base.OnActivated();
            _summaryAction.Active["HasResults"] =
                ViewCurrentObject?.AssessmentResults?.Count > 0;
        }

        private async void SummaryAction_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            var assessment = ViewCurrentObject;
            if (assessment?.AssessmentResults == null || assessment.AssessmentResults.Count == 0) return;

            _summaryAction.Enabled.SetItemValue("Processing", false);
            _summaryAction.Caption = "⏳ AI đang tóm tắt...";

            try
            {
                var aiService = Application.ServiceProvider.GetRequiredService<IAIAgentService>();
                var summary = await aiService.GenerateClassSummaryAsync(
                    assessment.Title,
                    assessment.Course?.CourseName ?? "",
                    assessment.AssessmentResults.ToList());

                Application.ShowViewStrategy.ShowMessage(summary, InformationType.Info, 15000);
            }
            catch (Exception ex)
            {
                Application.ShowViewStrategy.ShowMessage($"❌ Lỗi AI: {ex.Message}", InformationType.Error, 5000);
            }
            finally
            {
                _summaryAction.Enabled.SetItemValue("Processing", true);
                _summaryAction.Caption = "📋 AI: Tóm tắt cả lớp";
            }
        }
    }
}
