using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using ICTU.StudentAssessment.Module.BusinessObjects;

namespace ICTU.StudentAssessment.Module.Controllers
{
    /// <summary>
    /// Admin UX — Adds import/quick-action buttons to Admin list views:
    ///   • Student ListView  → "📥 Import CSV" button → /import-students
    ///   • Lecturer ListView → "📥 Import CSV" + "📚 Phân công hàng loạt"
    ///   • QuestionBank ListView → "📥 Import câu hỏi từ CSV" → /import-questions
    /// </summary>

    // ── Student bulk import ────────────────────────────────────────────────────
    public class StudentImportController : ObjectViewController<ListView, Student>
    {
        private SimpleAction _importAction = null!;

        protected override void OnFrameAssigned()
        {
            base.OnFrameAssigned();
            _importAction = new SimpleAction(this, "ImportStudentsCSV", "View")
            {
                Caption   = "📥 Import CSV",
                ToolTip   = "Thêm sinh viên hàng loạt từ file CSV",
                ImageName = "ModelEditor_ImportExport"
            };
            _importAction.Execute += (s, e) => Navigate("/import-students");
        }

        private void Navigate(string url)
        {
            // show URL as info — controllers in Module.dll cannot inject NavigationManager
            Application.ShowViewStrategy.ShowMessage(
                $"Mở trang import: <a href=\"{url}\" target=\"_self\">Nhấn vào đây</a> hoặc copy URL: {url}",
                InformationType.Info, 8000);
        }
    }

    // ── Lecturer bulk import + quick course assign ─────────────────────────────
    public class LecturerImportController : ObjectViewController<ListView, Lecturer>
    {
        private SimpleAction _importAction   = null!;
        private SimpleAction _assignAction   = null!;

        protected override void OnFrameAssigned()
        {
            base.OnFrameAssigned();

            _importAction = new SimpleAction(this, "ImportLecturersCSV", "View")
            {
                Caption   = "📥 Import Giảng viên",
                ToolTip   = "Thêm giảng viên hàng loạt từ CSV và tự động phân công học phần",
                ImageName = "ModelEditor_ImportExport"
            };
            _importAction.Execute += (s, e) => Navigate("/import-lecturers");

            _assignAction = new SimpleAction(this, "QuickAssignCourse", "View")
            {
                Caption   = "📚 Phân công học phần",
                ToolTip   = "Phân công nhanh học phần cho các giảng viên đã chọn",
                ImageName = "ModelEditor_Class",
                SelectionDependencyType = SelectionDependencyType.RequireSingleObject
            };
            _assignAction.Execute += QuickAssign_Execute;
        }

        private void Navigate(string url)
        {
            // show URL as info — controllers in Module.dll cannot inject NavigationManager
            Application.ShowViewStrategy.ShowMessage(
                $"Mở trang import: <a href=\"{url}\" target=\"_self\">Nhấn vào đây</a> hoặc copy URL: {url}",
                InformationType.Info, 8000);
        }

        private void QuickAssign_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            var lecturer = (Lecturer?)e.CurrentObject;
            if (lecturer == null) return;

            // Open lecturer detail view so admin can add CourseAssignments
            Application.ShowViewStrategy.ShowMessage(
                $"Mở hồ sơ GV «{lecturer.FullName}» → Tab 'Course Assignments' để phân công học phần.",
                InformationType.Info, 4000);
            var os = Application.CreateObjectSpace(typeof(Lecturer));
            var lec = os.GetObjectByKey<Lecturer>(lecturer.ID);
            var dv  = Application.CreateDetailView(os, lec);
            var svp = new ShowViewParameters(dv) { Context = TemplateContext.PopupWindow };
            Application.ShowViewStrategy.ShowView(svp, new ShowViewSource(Frame, null));
        }
    }

    // ── Question Bank import ───────────────────────────────────────────────────
    public class QuestionBankImportController : ObjectViewController<ListView, QuestionBank>
    {
        private SimpleAction _importAction = null!;

        protected override void OnFrameAssigned()
        {
            base.OnFrameAssigned();
            _importAction = new SimpleAction(this, "ImportQuestionsCSV", "View")
            {
                Caption   = "📥 Import từ CSV",
                ToolTip   = "Import câu hỏi hàng loạt từ file CSV",
                ImageName = "ModelEditor_ImportExport"
            };
            _importAction.Execute += (s, e) => Navigate("/import-questions");
        }

        private void Navigate(string url)
        {
            // show URL as info — controllers in Module.dll cannot inject NavigationManager
            Application.ShowViewStrategy.ShowMessage(
                $"Mở trang import: <a href=\"{url}\" target=\"_self\">Nhấn vào đây</a> hoặc copy URL: {url}",
                InformationType.Info, 8000);
        }
    }
}
