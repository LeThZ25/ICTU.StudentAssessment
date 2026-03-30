using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.ExpressApp.Model;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ICTU.StudentAssessment.Module.BusinessObjects
{
    /// <summary>
    /// Kết quả đánh giá - Assessment Result entity
    /// </summary>
    [DefaultClassOptions]
    [NavigationItem("Results")]
    [ImageName("Action_Report_Object_Excel")]
    [XafDisplayName("Kết quả bài thi")]
    public class AssessmentResult : BaseObject
    {
        #region Relationships

        [System.ComponentModel.DataAnnotations.Required]
        [XafDisplayName("Bài kiểm tra")]
        public virtual Guid AssessmentId { get; set; }
        public virtual Assessment Assessment { get; set; } = null!;

        [System.ComponentModel.DataAnnotations.Required]
        [XafDisplayName("Sinh viên")]
        public virtual Guid StudentId { get; set; }
        public virtual Student Student { get; set; } = null!;

        #endregion

        #region Submission

        /// <summary>
        /// JSON: { "questionId": "studentAnswer", ... }
        /// </summary>
        [XafDisplayName("Câu trả lời (JSON)")]
        [VisibleInListView(false)]
        public virtual string? AnswersJson { get; set; }

        [XafDisplayName("Thời gian nộp")]
        public virtual DateTime? SubmittedAt { get; set; }

        [XafDisplayName("Thời gian làm bài (phút)")]
        public virtual int TimeTakenMinutes { get; set; }

        [XafDisplayName("Lần thử thứ")]
        public virtual int AttemptNumber { get; set; } = 1;

        #endregion

        #region Scoring

        [XafDisplayName("Điểm Tổng")]
        [ModelDefault("DisplayFormat", "{0:n2}")]
        public virtual float Score { get; set; }

        [XafDisplayName("Điểm Chấm Tự Động")]
        [ModelDefault("DisplayFormat", "{0:n2}")]
        public virtual float AutoGradedScore { get; set; }

        [XafDisplayName("Điểm Chấm Tay (GV)")]
        [ModelDefault("DisplayFormat", "{0:n2}")]
        public virtual float ManualGradedScore { get; set; }

        [XafDisplayName("Câu Trả Lời Đúng")]
        public virtual int CorrectAnswers { get; set; }

        [XafDisplayName("Tổng Số Câu Đã Trả Lời")]
        public virtual int TotalAnswered { get; set; }

        #endregion

        #region Grading

        [XafDisplayName("Trạng thái chấm")]
        public virtual GradingStatus GradingStatus { get; set; } = GradingStatus.NotSubmitted;

        [StringLength(100)]
        [XafDisplayName("Người chấm")]
        public virtual string? GradedBy { get; set; }

        [XafDisplayName("Thời gian chấm")]
        public virtual DateTime? GradedAt { get; set; }

        #endregion

        #region Feedback

        [XafDisplayName("Nhận xét")]
        public virtual string? Feedback { get; set; }

        [XafDisplayName("Nhận xét từ AI")]
        public virtual string? AIFeedback { get; set; }

        [XafDisplayName("Đã duyệt nhận xét AI")]
        public virtual bool IsAIFeedbackApproved { get; set; }

        // ── AI Trợ giảng (Trụ cột 2 - Feature 1) ─────────────────────────────
        [XafDisplayName("Câu hỏi của sinh viên")]
        [VisibleInListView(false)]
        public virtual string? StudentQuestion { get; set; }

        [XafDisplayName("Giải đáp của AI")]
        [VisibleInListView(false)]
        public virtual string? AIAnswer { get; set; }

        #endregion

        #region Metadata

        [XafDisplayName("Ngày tạo")]
        public virtual DateTime CreatedDate { get; set; } = DateTime.Now;

        [XafDisplayName("Ghi chú")]
        public virtual string? Notes { get; set; }

        [StringLength(50)]
        [XafDisplayName("Địa chỉ IP")]
        public virtual string? IpAddress { get; set; }

        #endregion
    }
}
