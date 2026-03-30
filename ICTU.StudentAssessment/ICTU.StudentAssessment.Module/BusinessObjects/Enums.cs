namespace ICTU.StudentAssessment.Module.BusinessObjects
{
    /// <summary>
    /// Loại hình kiểm tra đánh giá
    /// </summary>
    public enum AssessmentType
    {
        Quiz = 0,
        Midterm = 1,
        Final = 2,
        Assignment = 3,
        Presentation = 4,
        LabExercise = 5,
        Project = 6
    }

    /// <summary>
    /// Trạng thái bài kiểm tra
    /// </summary>
    public enum AssessmentStatus
    {
        Draft            = 0,
        PendingApproval  = 1,   // Đang chờ Admin duyệt (semi-auto approval)
        Published        = 2,
        InProgress       = 3,
        Completed        = 4,
        Graded           = 5,
        Archived         = 6
    }

    /// <summary>
    /// Hình thức đào tạo
    /// </summary>
    public enum LearningModeType
    {
        Online = 0,
        Offline = 1,
        Blended = 2
    }

    /// <summary>
    /// Mức độ khó
    /// </summary>
    public enum DifficultyLevel
    {
        Easy = 0,
        Medium = 1,
        Hard = 2,
        VeryHard = 3
    }

    /// <summary>
    /// Loại câu hỏi
    /// </summary>
    public enum QuestionType
    {
        MultipleChoice = 0,
        TrueFalse = 1,
        ShortAnswer = 2,
        Essay = 3,
        FillInTheBlank = 4,
        Matching = 5,
        Coding = 6
    }

    /// <summary>
    /// Trạng thái đăng ký học
    /// </summary>
    public enum EnrollmentStatus
    {
        Active = 0,
        Withdrawn = 1,
        Completed = 2,
        Failed = 3
    }

    /// <summary>
    /// Trạng thái chấm bài
    /// </summary>
    public enum GradingStatus
    {
        NotSubmitted = 0,
        Submitted = 1,
        AutoGraded = 2,
        ManuallyGraded = 3,
        Reviewed = 4
    }

    /// <summary>
    /// Vai trò người dùng
    /// </summary>
    public enum UserRole
    {
        Admin = 0,
        Lecturer = 1,
        DepartmentHead = 2
    }
}
