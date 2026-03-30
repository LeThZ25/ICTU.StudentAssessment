using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using ICTU.StudentAssessment.Module.BusinessObjects;
using ICTU.StudentAssessment.Module.Services;

namespace ICTU.StudentAssessment.Module.Controllers
{
    /// <summary>
    /// Controller quản lý trạng thái bài kiểm tra (EF Core version).
    /// Lifecycle: Draft → Published → InProgress → Completed → Graded → Archived
    /// </summary>
    public class AssessmentWorkflowController : ObjectViewController<DetailView, Assessment>
    {
        private SimpleAction _publishAction;
        private SimpleAction _startAction;
        private SimpleAction _completeAction;
        private SimpleAction _gradeAllAction;
        private SimpleAction _archiveAction;

        public AssessmentWorkflowController()
        {
            _publishAction = new SimpleAction(this, "PublishAssessment", PredefinedCategory.Edit)
            {
                Caption = "📢 Phát hành",
                ToolTip = "Phát hành bài kiểm tra cho sinh viên",
                ConfirmationMessage = "Bạn có chắc muốn phát hành bài kiểm tra này?",
                ImageName = "Actions_Check"
            };
            _publishAction.Execute += PublishAction_Execute;

            _startAction = new SimpleAction(this, "StartAssessment", PredefinedCategory.Edit)
            {
                Caption = "▶️ Bắt đầu",
                ToolTip = "Bắt đầu bài kiểm tra",
                ImageName = "Actions_Play"
            };
            _startAction.Execute += StartAction_Execute;

            _completeAction = new SimpleAction(this, "CompleteAssessment", PredefinedCategory.Edit)
            {
                Caption = "⏹️ Kết thúc",
                ToolTip = "Kết thúc bài kiểm tra",
                ConfirmationMessage = "Bạn có chắc muốn kết thúc bài kiểm tra này?",
                ImageName = "Actions_Stop"
            };
            _completeAction.Execute += CompleteAction_Execute;

            _gradeAllAction = new SimpleAction(this, "GradeAllSubmissions", PredefinedCategory.Edit)
            {
                Caption = "📝 Chấm tự động",
                ToolTip = "Tự động chấm điểm tất cả bài nộp (câu hỏi trắc nghiệm)",
                ImageName = "BO_Validation"
            };
            _gradeAllAction.Execute += GradeAllAction_Execute;

            _archiveAction = new SimpleAction(this, "ArchiveAssessment", PredefinedCategory.Edit)
            {
                Caption = "📦 Lưu trữ",
                ToolTip = "Lưu trữ bài kiểm tra",
                ImageName = "Actions_Archive"
            };
            _archiveAction.Execute += ArchiveAction_Execute;
        }

        protected override void OnActivated()
        {
            base.OnActivated();
            UpdateActionStates();
            View.CurrentObjectChanged += (s, e) => UpdateActionStates();
        }

        private void UpdateActionStates()
        {
            var assessment = ViewCurrentObject;
            if (assessment == null) return;

            _publishAction.Enabled.SetItemValue("StatusCheck",
                assessment.Status == AssessmentStatus.Draft);
            _startAction.Enabled.SetItemValue("StatusCheck",
                assessment.Status == AssessmentStatus.Published);
            _completeAction.Enabled.SetItemValue("StatusCheck",
                assessment.Status == AssessmentStatus.InProgress);
            _gradeAllAction.Enabled.SetItemValue("StatusCheck",
                assessment.Status == AssessmentStatus.Completed);
            _archiveAction.Enabled.SetItemValue("StatusCheck",
                assessment.Status == AssessmentStatus.Graded);
        }

        private void PublishAction_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            var assessment = ViewCurrentObject;

            if (assessment.AssessmentQuestions.Count == 0)
            {
                throw new UserFriendlyException(
                    "Bài kiểm tra phải có ít nhất một câu hỏi trước khi phát hành.");
            }

            if (assessment.LearningMode != LearningModeType.Offline)
            {
                if (assessment.StartTime == null || assessment.EndTime == null)
                {
                    throw new UserFriendlyException(
                        "Bài kiểm tra online/blended phải có thời gian bắt đầu và kết thúc.");
                }
                if (assessment.EndTime <= assessment.StartTime)
                {
                    throw new UserFriendlyException(
                        "Thời gian kết thúc phải sau thời gian bắt đầu.");
                }
            }

            assessment.Status = AssessmentStatus.Published;
            assessment.PublishedDate = DateTime.Now;
            assessment.TotalQuestions = assessment.AssessmentQuestions.Count;
            ObjectSpace.CommitChanges();
            UpdateActionStates();

            Application.ShowViewStrategy.ShowMessage(
                "Bài kiểm tra đã được phát hành thành công!");
        }

        private void StartAction_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            ViewCurrentObject.Status = AssessmentStatus.InProgress;
            ObjectSpace.CommitChanges();
            UpdateActionStates();
            Application.ShowViewStrategy.ShowMessage("Bài kiểm tra đã bắt đầu!");
        }

        private void CompleteAction_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            ViewCurrentObject.Status = AssessmentStatus.Completed;
            ObjectSpace.CommitChanges();
            UpdateActionStates();
            Application.ShowViewStrategy.ShowMessage("Bài kiểm tra đã kết thúc. Bạn có thể chấm điểm.");
        }

        private void GradeAllAction_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            var assessment = ViewCurrentObject;
            var gradeService = new AutoGradeService();
            int gradedCount = 0;

            foreach (var result in assessment.AssessmentResults)
            {
                if (result.GradingStatus == GradingStatus.Submitted ||
                    result.GradingStatus == GradingStatus.NotSubmitted)
                {
                    gradeService.AutoGradeResult(result);
                    gradedCount++;
                }
            }

            assessment.Status = AssessmentStatus.Graded;
            ObjectSpace.CommitChanges();
            UpdateActionStates();
            Application.ShowViewStrategy.ShowMessage($"Đã chấm tự động {gradedCount} bài nộp!");
        }

        private void ArchiveAction_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            ViewCurrentObject.Status = AssessmentStatus.Archived;
            ObjectSpace.CommitChanges();
            UpdateActionStates();
            Application.ShowViewStrategy.ShowMessage("Bài kiểm tra đã được lưu trữ.");
        }
    }
}
