using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Security;
using DevExpress.ExpressApp.Updating;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using DevExpress.Persistent.Base;
using ICTU.StudentAssessment.Module.BusinessObjects;

namespace ICTU.StudentAssessment.Module.DatabaseUpdate
{
    /// <summary>
    /// Database updater — seeds initial data on first run (EF Core version).
    /// </summary>
    public class Updater : ModuleUpdater
    {
        public Updater(IObjectSpace objectSpace, Version currentDBVersion)
            : base(objectSpace, currentDBVersion) { }

        public override void UpdateDatabaseAfterUpdateSchema()
        {
            base.UpdateDatabaseAfterUpdateSchema();

            CreateRoles();
            CreateAdminUser();
            CreateSampleLecturer();
            CreateSampleSemesters();
            CreateSampleCourses();
            CreateSampleCourseAssignments();
            CreateSampleStudents();

            ObjectSpace.CommitChanges();
        }

        private void CreateRoles()
        {
            // ── Admin role ──────────────────────────────────────────────────────
            var adminRole = ObjectSpace.FirstOrDefault<PermissionPolicyRole>(
                r => r.Name == "Admin");
            if (adminRole == null)
            {
                adminRole = ObjectSpace.CreateObject<PermissionPolicyRole>();
                adminRole.Name = "Admin";
                adminRole.IsAdministrative = true; // full access — no further config needed
            }

            // ── Lecturer role ────────────────────────────────────────────────────
            var lecturerRole = ObjectSpace.FirstOrDefault<PermissionPolicyRole>(
                r => r.Name == "Lecturer");
            if (lecturerRole == null)
            {
                lecturerRole = ObjectSpace.CreateObject<PermissionPolicyRole>();
                lecturerRole.Name = "Lecturer";
                lecturerRole.IsAdministrative = false;

                // ── Navigation permissions ────────────────────────────────────
                // Dashboard — PHẢI CÓ để thấy mục Dashboard trong sidebar
                lecturerRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Dashboard", SecurityPermissionState.Allow);
                lecturerRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Dashboard/Items/DashboardNavigationItem", SecurityPermissionState.Allow);

                lecturerRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Assessments", SecurityPermissionState.Allow);
                lecturerRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Assessments/Items/Assessment", SecurityPermissionState.Allow);
                lecturerRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Assessments/Items/Assessment_Question", SecurityPermissionState.Allow);
                lecturerRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Assessments/Items/Question_Bank", SecurityPermissionState.Allow);
                lecturerRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Academic", SecurityPermissionState.Allow);
                lecturerRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Academic/Items/Course", SecurityPermissionState.Allow);
                lecturerRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Academic/Items/Course_Assignment", SecurityPermissionState.Allow);
                lecturerRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Academic/Items/Enrollment", SecurityPermissionState.Allow);
                lecturerRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Academic/Items/Semester", SecurityPermissionState.Allow);
                lecturerRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Personnel", SecurityPermissionState.Allow);
                lecturerRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Personnel/Items/Lecturer", SecurityPermissionState.Allow);
                lecturerRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Personnel/Items/Student", SecurityPermissionState.Allow);
                lecturerRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Results", SecurityPermissionState.Allow);
                lecturerRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Results/Items/Assessment_Result", SecurityPermissionState.Allow);

                // ── Type permissions ──────────────────────────────────────────
                lecturerRole.AddTypePermission<DashboardNavigationItem>(
                    SecurityOperations.ReadOnlyAccess, SecurityPermissionState.Allow);
                lecturerRole.AddTypePermission<Assessment>(
                    SecurityOperations.ReadWriteAccess, SecurityPermissionState.Allow);
                lecturerRole.AddTypePermission<AssessmentQuestion>(
                    SecurityOperations.ReadWriteAccess, SecurityPermissionState.Allow);
                lecturerRole.AddTypePermission<QuestionBank>(
                    SecurityOperations.ReadWriteAccess, SecurityPermissionState.Allow);
                lecturerRole.AddTypePermission<AssessmentResult>(
                    SecurityOperations.ReadWriteAccess, SecurityPermissionState.Allow);
                lecturerRole.AddTypePermission<Course>(
                    SecurityOperations.ReadOnlyAccess, SecurityPermissionState.Allow);
                lecturerRole.AddTypePermission<CourseAssignment>(
                    SecurityOperations.ReadOnlyAccess, SecurityPermissionState.Allow);
                lecturerRole.AddTypePermission<Enrollment>(
                    SecurityOperations.ReadOnlyAccess, SecurityPermissionState.Allow);
                lecturerRole.AddTypePermission<Semester>(
                    SecurityOperations.ReadOnlyAccess, SecurityPermissionState.Allow);
                lecturerRole.AddTypePermission<Student>(
                    SecurityOperations.ReadOnlyAccess, SecurityPermissionState.Allow);
                lecturerRole.AddTypePermission<Lecturer>(
                    SecurityOperations.ReadOnlyAccess, SecurityPermissionState.Allow);
            }

            // ── DepartmentHead role ──────────────────────────────────────────────
            var headRole = ObjectSpace.FirstOrDefault<PermissionPolicyRole>(
                r => r.Name == "DepartmentHead");
            if (headRole == null)
            {
                headRole = ObjectSpace.CreateObject<PermissionPolicyRole>();
                headRole.Name = "DepartmentHead";
                headRole.IsAdministrative = false;

                headRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Assessments", SecurityPermissionState.Allow);
                headRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Assessments/Items/Assessment", SecurityPermissionState.Allow);
                headRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Results", SecurityPermissionState.Allow);
                headRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Results/Items/Assessment_Result", SecurityPermissionState.Allow);
                headRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Academic", SecurityPermissionState.Allow);
                headRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Academic/Items/Course", SecurityPermissionState.Allow);
                headRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Personnel", SecurityPermissionState.Allow);
                headRole.AddNavigationPermission(
                    @"Application/NavigationItems/Items/Personnel/Items/Student", SecurityPermissionState.Allow);

                headRole.AddTypePermission<Assessment>(
                    SecurityOperations.ReadOnlyAccess, SecurityPermissionState.Allow);
                headRole.AddTypePermission<AssessmentResult>(
                    SecurityOperations.ReadOnlyAccess, SecurityPermissionState.Allow);
                headRole.AddTypePermission<Student>(
                    SecurityOperations.ReadOnlyAccess, SecurityPermissionState.Allow);
                headRole.AddTypePermission<Course>(
                    SecurityOperations.ReadOnlyAccess, SecurityPermissionState.Allow);
            }
        }

        private void CreateAdminUser()
        {
            var admin = ObjectSpace.FirstOrDefault<ApplicationUser>(
                u => u.UserName == "admin");
            if (admin == null)
            {
                admin = ObjectSpace.CreateObject<ApplicationUser>();
                admin.UserName = "admin";
                admin.SetPassword("admin123");
                // Required: create the login info so AuthenticationMixedV2 can find this user
                ((ISecurityUserWithLoginInfo)admin).CreateUserLoginInfo(
                    SecurityDefaults.PasswordAuthentication,
                    ObjectSpace.GetKeyValueAsString(admin));

                var adminRole = ObjectSpace.FirstOrDefault<PermissionPolicyRole>(
                    r => r.Name == "Admin");
                if (adminRole != null)
                    admin.Roles.Add(adminRole);
            }
        }

        private void CreateSampleLecturer()
        {
            // Lecturer user account
            var lecturerUser = ObjectSpace.FirstOrDefault<ApplicationUser>(
                u => u.UserName == "lecturer@ictu.edu.vn");
            if (lecturerUser == null)
            {
                lecturerUser = ObjectSpace.CreateObject<ApplicationUser>();
                lecturerUser.UserName = "lecturer@ictu.edu.vn";
                lecturerUser.SetPassword("lecturer123");
                // Required: create the login info so AuthenticationMixedV2 can find this user
                ((ISecurityUserWithLoginInfo)lecturerUser).CreateUserLoginInfo(
                    SecurityDefaults.PasswordAuthentication,
                    ObjectSpace.GetKeyValueAsString(lecturerUser));

                var lecturerRole = ObjectSpace.FirstOrDefault<PermissionPolicyRole>(
                    r => r.Name == "Lecturer");
                if (lecturerRole != null)
                    lecturerUser.Roles.Add(lecturerRole);
            }

            // Lecturer business object
            var lecturer = ObjectSpace.FirstOrDefault<Lecturer>(
                l => l.EmployeeCode == "GV001");
            if (lecturer == null)
            {
                lecturer = ObjectSpace.CreateObject<Lecturer>();
                lecturer.EmployeeCode = "GV001";
                lecturer.FullName = "Nguyễn Văn An";
                lecturer.Email = "lecturer@ictu.edu.vn";
                lecturer.Phone = "0912345678";
                lecturer.Department = "Khoa Công nghệ thông tin";
                lecturer.Title = "Giảng viên";
                lecturer.Degree = "Thạc sĩ";
            }

            var lecturer2 = ObjectSpace.FirstOrDefault<Lecturer>(
                l => l.EmployeeCode == "GV002");
            if (lecturer2 == null)
            {
                lecturer2 = ObjectSpace.CreateObject<Lecturer>();
                lecturer2.EmployeeCode = "GV002";
                lecturer2.FullName = "Trần Thị Bình";
                lecturer2.Email = "lecturer2@ictu.edu.vn";
                lecturer2.Phone = "0923456789";
                lecturer2.Department = "Khoa Công nghệ thông tin";
                lecturer2.Title = "Giảng viên chính";
                lecturer2.Degree = "Tiến sĩ";
            }
        }

        private void CreateSampleSemesters()
        {
            if (ObjectSpace.FirstOrDefault<Semester>(s => s.SemesterName == "Học kỳ 1 - 2025-2026") == null)
            {
                var s1 = ObjectSpace.CreateObject<Semester>();
                s1.SemesterName = "Học kỳ 1 - 2025-2026";
                s1.Year = 2025;
                s1.SemesterNumber = 1;
                s1.StartDate = new DateTime(2025, 9, 1);
                s1.EndDate = new DateTime(2026, 1, 15);
                s1.IsActive = false;
            }

            if (ObjectSpace.FirstOrDefault<Semester>(s => s.SemesterName == "Học kỳ 2 - 2025-2026") == null)
            {
                var s2 = ObjectSpace.CreateObject<Semester>();
                s2.SemesterName = "Học kỳ 2 - 2025-2026";
                s2.Year = 2026;
                s2.SemesterNumber = 2;
                s2.StartDate = new DateTime(2026, 2, 1);
                s2.EndDate = new DateTime(2026, 6, 30);
                s2.IsActive = true;
            }
        }

        private void CreateSampleCourses()
        {
            CreateCourse("IT001", "Nhập môn lập trình", 3, 30, 15,
                "Giới thiệu cơ bản về lập trình với C/C++", LearningModeType.Blended);
            CreateCourse("IT002", "Cấu trúc dữ liệu và giải thuật", 4, 45, 15,
                "Các cấu trúc dữ liệu cơ bản và giải thuật", LearningModeType.Blended);
            CreateCourse("IT003", "Cơ sở dữ liệu", 3, 30, 15,
                "Thiết kế và quản trị cơ sở dữ liệu quan hệ", LearningModeType.Blended);
            CreateCourse("IT004", "Lập trình hướng đối tượng", 3, 30, 15,
                "Lập trình OOP với C# và .NET", LearningModeType.Blended);
            CreateCourse("IT005", "Mạng máy tính", 3, 30, 15,
                "Kiến trúc và giao thức mạng", LearningModeType.Offline);
            CreateCourse("IT006", "Công nghệ phần mềm", 3, 30, 15,
                "Quy trình phát triển phần mềm", LearningModeType.Online);
            CreateCourse("IT007", "Trí tuệ nhân tạo", 3, 30, 15,
                "Các thuật toán AI cơ bản và ứng dụng", LearningModeType.Blended);
        }

        private void CreateCourse(string code, string name, int credits,
            int theoryHours, int practiceHours, string description, LearningModeType mode)
        {
            if (ObjectSpace.FirstOrDefault<Course>(c => c.CourseCode == code) == null)
            {
                var course = ObjectSpace.CreateObject<Course>();
                course.CourseCode = code;
                course.CourseName = name;
                course.Credits = credits;
                course.TheoryHours = theoryHours;
                course.PracticeHours = practiceHours;
                course.Description = description;
                course.DefaultLearningMode = mode;
            }
        }

        private void CreateSampleCourseAssignments()
        {
            var lecturer = ObjectSpace.FirstOrDefault<Lecturer>(l => l.EmployeeCode == "GV001");
            if (lecturer == null) return;

            var activeSemester = ObjectSpace.FirstOrDefault<Semester>(s => s.IsActive);
            if (activeSemester == null) return;

            var courses = ObjectSpace.GetObjects<Course>();
            foreach (var course in courses)
            {
                var assignment = ObjectSpace.FirstOrDefault<CourseAssignment>(ca => ca.LecturerId == lecturer.ID && ca.CourseId == course.ID && ca.SemesterId == activeSemester.ID);
                if (assignment == null)
                {
                    assignment = ObjectSpace.CreateObject<CourseAssignment>();
                    assignment.CourseId = course.ID;
                    assignment.Course = course;
                    assignment.LecturerId = lecturer.ID;
                    assignment.Lecturer = lecturer;
                    assignment.SemesterId = activeSemester.ID;
                    assignment.Semester = activeSemester;
                    assignment.MaxStudents = 50;
                    assignment.ClassGroup = "01";
                }
            }
        }

        private void CreateSampleStudents()
        {
            CreateStudent("SV2024001", "Lê Minh Tuấn", "tuan.lm@sv.ictu.edu.vn", "CNTT1-K18", 2024);
            CreateStudent("SV2024002", "Phạm Thị Hương", "huong.pt@sv.ictu.edu.vn", "CNTT1-K18", 2024);
            CreateStudent("SV2024003", "Ngô Đức Thịnh", "thinh.nd@sv.ictu.edu.vn", "CNTT1-K18", 2024);
            CreateStudent("SV2024004", "Hoàng Thị Mai", "mai.ht@sv.ictu.edu.vn", "CNTT2-K18", 2024);
            CreateStudent("SV2024005", "Vũ Văn Hùng", "hung.vv@sv.ictu.edu.vn", "CNTT2-K18", 2024);
            CreateStudent("SV2023001", "Đỗ Thị Lan", "lan.dt@sv.ictu.edu.vn", "CNTT1-K17", 2023);
            CreateStudent("SV2023002", "Bùi Quang Minh", "minh.bq@sv.ictu.edu.vn", "CNTT1-K17", 2023);
            CreateStudent("SV2023003", "Trịnh Thành Nam", "nam.tt@sv.ictu.edu.vn", "CNTT2-K17", 2023);
            CreateStudent("SV2023004", "Lý Thị Oanh", "oanh.lt@sv.ictu.edu.vn", "CNTT2-K17", 2023);
            CreateStudent("SV2023005", "Nguyễn Hoàng Phúc", "phuc.nh@sv.ictu.edu.vn", "CNTT2-K17", 2023);
        }

        private void CreateStudent(string code, string name, string email, string className, int year)
        {
            if (ObjectSpace.FirstOrDefault<Student>(s => s.StudentCode == code) == null)
            {
                var student = ObjectSpace.CreateObject<Student>();
                student.StudentCode = code;
                student.FullName = name;
                student.Email = email;
                student.ClassName = className;
                student.YearOfAdmission = year;
            }
        }
    }
}
