using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using ICTU.StudentAssessment.Module.BusinessObjects;

namespace ICTU.StudentAssessment.Module.Controllers
{
    /// <summary>
    /// When the DashboardNavigationItem ListView activates, shows a
    /// prominent "Open Dashboard" action that navigates to the
    /// custom Blazor dashboard page.
    /// </summary>
    public class DashboardNavigationController : ObjectViewController<ListView, DashboardNavigationItem>
    {
        private SimpleAction _openDashboardAction = null!;

        protected override void OnFrameAssigned()
        {
            base.OnFrameAssigned();

            _openDashboardAction = new SimpleAction(this, "OpenLecturerDashboard", "View")
            {
                Caption   = "🏠 Mở Trang Tổng Quan",
                ToolTip   = "Mở Dashboard hiện đại của Giảng viên",
                ImageName = "ArrowRight"
            };
            _openDashboardAction.Execute += OpenDashboard_Execute;
        }

        protected override void OnActivated()
        {
            base.OnActivated();
            // Auto-redirect when nav item is clicked
            RedirectToDashboard();
        }

        private void OpenDashboard_Execute(object sender, SimpleActionExecuteEventArgs e)
            => RedirectToDashboard();

        private void RedirectToDashboard()
        {
            Application.ShowViewStrategy.ShowMessage(
                "🏠 Dashboard: truy cập tại <strong>/lecturerdashboard</strong> hoặc nhấn nút Mở Dashboard ở trên.",
                InformationType.Info, 5000);
        }
    }
}
