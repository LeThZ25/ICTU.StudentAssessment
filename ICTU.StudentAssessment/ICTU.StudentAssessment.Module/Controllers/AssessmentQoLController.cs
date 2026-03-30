using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using ICTU.StudentAssessment.Module.BusinessObjects;
using ICTU.StudentAssessment.Module.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ICTU.StudentAssessment.Module.Controllers
{
    /// <summary>
    /// Cho phép giảng viên sao chép (Clone) một Assessment nhanh chóng.
    /// Action xuất hiện trên cả ListView và DetailView của Assessment.
    /// </summary>
    public class CloneAssessmentController : ObjectViewController<ObjectView, Assessment>
    {
        private SimpleAction _cloneAction = null!;

        protected override void OnFrameAssigned()
        {
            base.OnFrameAssigned();

            _cloneAction = new SimpleAction(this, "CloneAssessment", "Edit")
            {
                Caption = "📋 Sao chép",
                ToolTip = "Tạo một bản sao của bài kiểm tra này",
                ImageName = "Copy",
                SelectionDependencyType = SelectionDependencyType.RequireSingleObject
            };
            _cloneAction.Execute += CloneAction_Execute;
        }

        private void CloneAction_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            var source = (Assessment)View.CurrentObject;

            using var os = Application.CreateObjectSpace(typeof(Assessment));
            var clone = os.CreateObject<Assessment>();

            clone.Title           = source.Title + " (Bản sao)";
            clone.Description     = source.Description;
            clone.CourseId        = source.CourseId;
            clone.LecturerId      = source.LecturerId;
            clone.AssessmentType  = source.AssessmentType;
            clone.LearningMode    = source.LearningMode;
            clone.WeightPercent   = source.WeightPercent;
            clone.MaxScore        = source.MaxScore;
            clone.PassingScore    = source.PassingScore;
            clone.DurationMinutes = source.DurationMinutes;
            clone.TotalQuestions  = source.TotalQuestions;
            clone.ShuffleQuestions= source.ShuffleQuestions;
            clone.ShowResultImmediately = source.ShowResultImmediately;
            clone.Instructions    = source.Instructions;
            clone.Status          = AssessmentStatus.Draft; // clone always starts as Draft

            os.CommitChanges();

            // Navigate to the cloned object
            var space = Application.CreateObjectSpace(typeof(Assessment));
            var reloaded = space.GetObject(clone);
            var detailView = Application.CreateDetailView(space, reloaded);
            e.ShowViewParameters.CreatedView = detailView;
        }
    }

}
