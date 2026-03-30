using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using ICTU.StudentAssessment.Module.BusinessObjects;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace ICTU.StudentAssessment.Blazor.Server
{
    /// <summary>
    /// Window-level controller that lives in Blazor.Server (has access to NavigationManager).
    /// Detects activation of DashboardNavigationItem views and redirects to /lecturerdashboard.
    /// Also provides quick-access navigation buttons at the top of the XAF window.
    /// </summary>
    public class BlazorNavigationController : WindowController
    {
        private SimpleAction _dashboardAction = null!;
        private SimpleAction _importStudentsAction = null!;
        private SimpleAction _importLecturersAction = null!;
        private SimpleAction _importQuestionsAction = null!;

        protected override void OnFrameAssigned()
        {
            base.OnFrameAssigned();

            // ── Dashboard shortcut (always visible in window toolbar) ──────
            _dashboardAction = new SimpleAction(this, "BlazorOpenDashboard", "View")
            {
                Caption   = "🏠 Dashboard",
                ToolTip   = "Mở trang Dashboard tổng quan",
                ImageName = "ArrowRight"
            };
            _dashboardAction.Execute += (_, _) => NavigateTo("/lecturerdashboard");

            // ── Import shortcuts (visible in window toolbar for admin) ──────
            _importStudentsAction = new SimpleAction(this, "BlazorImportStudents", "View")
            {
                Caption   = "📥 Import Sinh viên",
                ToolTip   = "Mở trang import sinh viên từ CSV",
                ImageName = "ModelEditor_ImportExport"
            };
            _importStudentsAction.Execute += (_, _) => NavigateTo("/import-students");

            _importLecturersAction = new SimpleAction(this, "BlazorImportLecturers", "View")
            {
                Caption   = "📥 Import Giảng viên",
                ToolTip   = "Mở trang import giảng viên + phân công học phần",
                ImageName = "ModelEditor_ImportExport"
            };
            _importLecturersAction.Execute += (_, _) => NavigateTo("/import-lecturers");

            _importQuestionsAction = new SimpleAction(this, "BlazorImportQuestions", "View")
            {
                Caption   = "📥 Import Câu hỏi",
                ToolTip   = "Mở trang import câu hỏi ngân hàng từ CSV",
                ImageName = "ModelEditor_ImportExport"
            };
            _importQuestionsAction.Execute += (_, _) => NavigateTo("/import-questions");

            Frame.ViewChanged += Frame_ViewChanged;
        }

        private void Frame_ViewChanged(object? sender, ViewChangedEventArgs e)
        {
            // Auto-redirect when Dashboard nav item is selected
            if (Frame?.View?.ObjectTypeInfo?.Type == typeof(DashboardNavigationItem))
                NavigateTo("/lecturerdashboard");
        }

        private void NavigateTo(string url)
        {
            try
            {
                var nav = Application.ServiceProvider.GetRequiredService<NavigationManager>();
                nav.NavigateTo(url, forceLoad: false);
            }
            catch (Exception ex)
            {
                Application.ShowViewStrategy.ShowMessage(
                    $"Truy cập: {url} | Lỗi: {ex.Message}", InformationType.Warning, 4000);
            }
        }
    }
}
