using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Security;
using ICTU.StudentAssessment.Module.BusinessObjects;

namespace ICTU.StudentAssessment.Module.Controllers
{
    /// <summary>
    /// Controller tự động lọc dữ liệu theo giảng viên đang đăng nhập.
    /// Ensures lecturers only see their own courses, assessments, and results.
    /// </summary>
    public class LecturerDataFilterController : ViewController
    {
        public LecturerDataFilterController()
        {
            TargetViewType = ViewType.ListView;
        }

        protected override void OnActivated()
        {
            base.OnActivated();
            ApplyLecturerFilter();
        }

        private void ApplyLecturerFilter()
        {
            var currentUserId = SecuritySystem.CurrentUserId;
            if (currentUserId == null) return;

            // Admins see everything
            if (SecuritySystem.CurrentUser is ApplicationUser currentUserObj && 
                currentUserObj.Roles.Any(r => r.IsAdministrative))
                return;

            var objectType = ((ListView)View).ObjectTypeInfo?.Type;
            if (objectType == null) return;

            var lecturerOid = GetCurrentLecturerOid();
            if (lecturerOid == Guid.Empty) return;

            if (objectType == typeof(Assessment))
            {
                ((ListView)View).CollectionSource.Criteria["LecturerFilter"] =
                    CriteriaOperator.Parse("LecturerId = ?", lecturerOid);
            }
            else if (objectType == typeof(CourseAssignment))
            {
                ((ListView)View).CollectionSource.Criteria["LecturerFilter"] =
                    CriteriaOperator.Parse("LecturerId = ?", lecturerOid);
            }
            else if (objectType == typeof(QuestionBank))
            {
                ((ListView)View).CollectionSource.Criteria["LecturerFilter"] =
                    CriteriaOperator.Parse("LecturerId = ?", lecturerOid);
            }
            else if (objectType == typeof(AssessmentResult))
            {
                ((ListView)View).CollectionSource.Criteria["LecturerFilter"] =
                    CriteriaOperator.Parse("Assessment.LecturerId = ?", lecturerOid);
            }
        }

        private Guid GetCurrentLecturerOid()
        {
            try
            {
                var currentUser = SecuritySystem.CurrentUser;
                if (currentUser == null) return Guid.Empty;

                var userEmail = currentUser.GetType()
                    .GetProperty("UserName")?.GetValue(currentUser)?.ToString();
                if (string.IsNullOrEmpty(userEmail)) return Guid.Empty;

                var lecturer = ObjectSpace.FirstOrDefault<Lecturer>(
                    l => l.Email == userEmail);
                return lecturer?.ID ?? Guid.Empty;
            }
            catch
            {
                return Guid.Empty;
            }
        }
    }
}
