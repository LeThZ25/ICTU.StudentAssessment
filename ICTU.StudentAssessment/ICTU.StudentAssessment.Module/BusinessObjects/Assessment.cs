using DevExpress.ExpressApp.ConditionalAppearance;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ICTU.StudentAssessment.Module.BusinessObjects
{
    /// <summary>
    /// Bài kiểm tra / Đánh giá - Assessment entity (central entity)
    /// </summary>
    [DefaultClassOptions]
    [NavigationItem("Assessments")]
    [DefaultProperty(nameof(Title))]
    [ImageName("BO_Task")]
    [XafDisplayName("Phiên đánh giá (Bài kiểm tra)")]
    // ── Conditional Appearance: tô màu theo trạng thái ──────────────────────
    [Appearance("StatusDraft",
        AppearanceItemType.ViewItem, "Status = 'Draft'",
        TargetItems = "Status", BackColor = "LightGray",
        Context = "ListView")]
    [Appearance("StatusPublished",
        AppearanceItemType.ViewItem, "Status = 'Published'",
        TargetItems = "Status", BackColor = "PaleGreen",
        Context = "ListView")]
    [Appearance("StatusInProgress",
        AppearanceItemType.ViewItem, "Status = 'InProgress'",
        TargetItems = "Status", BackColor = "LightBlue",
        Context = "ListView")]
    [Appearance("StatusGraded",
        AppearanceItemType.ViewItem, "Status = 'Graded'",
        TargetItems = "Status", BackColor = "LightYellow",
        Context = "ListView")]
    [Appearance("StatusArchived",
        AppearanceItemType.ViewItem, "Status = 'Archived'",
        TargetItems = "Status", BackColor = "LightCoral",
        Context = "ListView")]
    public class Assessment : BaseObject
    {
        #region Basic Information

        [System.ComponentModel.DataAnnotations.Required]
        [StringLength(300)]
        [XafDisplayName("Tiêu đề")]
        public virtual string Title { get; set; } = "";

        [XafDisplayName("Mô tả")]
        public virtual string? Description { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        [Browsable(false)]
        public virtual Guid CourseId { get; set; }
        [XafDisplayName("Học phần")]
        public virtual Course Course { get; set; } = null!;

        [System.ComponentModel.DataAnnotations.Required]
        [Browsable(false)]
        public virtual Guid LecturerId { get; set; }
        [XafDisplayName("Giảng viên")]
        public virtual Lecturer Lecturer { get; set; } = null!;

        #endregion

        #region Assessment Configuration

        [XafDisplayName("Loại đánh giá")]
        public virtual AssessmentType AssessmentType { get; set; }

        [XafDisplayName("Hình thức")]
        public virtual LearningModeType LearningMode { get; set; } = LearningModeType.Blended;

        [XafDisplayName("Trọng số (%)")]
        public virtual float WeightPercent { get; set; }

        [XafDisplayName("Điểm tối đa")]
        public virtual float MaxScore { get; set; } = 10.0f;

        [XafDisplayName("Điểm đạt")]
        public virtual float PassingScore { get; set; } = 5.0f;

        [XafDisplayName("Thời gian làm bài (phút)")]
        public virtual int DurationMinutes { get; set; }

        [XafDisplayName("Tổng số câu hỏi")]
        public virtual int TotalQuestions { get; set; }

        [XafDisplayName("Xáo trộn câu hỏi")]
        public virtual bool ShuffleQuestions { get; set; }

        [XafDisplayName("Hiển thị kết quả ngay")]
        public virtual bool ShowResultImmediately { get; set; }

        #endregion

        #region Schedule

        [XafDisplayName("Thời gian bắt đầu")]
        public virtual DateTime? StartTime { get; set; }

        [XafDisplayName("Thời gian kết thúc")]
        public virtual DateTime? EndTime { get; set; }

        #endregion

        #region Status & Metadata

        [XafDisplayName("Trạng thái")]
        public virtual AssessmentStatus Status { get; set; } = AssessmentStatus.Draft;

        [XafDisplayName("Ngày tạo")]
        public virtual DateTime CreatedDate { get; set; } = DateTime.Now;

        [XafDisplayName("Ngày phát hành")]
        public virtual DateTime? PublishedDate { get; set; }

        [XafDisplayName("Hướng dẫn làm bài")]
        public virtual string? Instructions { get; set; }

        /// <summary>
        /// TASK 3 — Giảng viên đã đính kèm file đáp án.
        /// Khi true + ≥20 câu hỏi → Tự động phê duyệt không cần Admin.
        /// </summary>
        [XafDisplayName("Có file đáp án đính kèm")]
        public virtual bool HasAnswerFile { get; set; }

        [XafDisplayName("Đề/Đáp án đính kèm (PDF/Word)")]
        public virtual FileData? AnswerFile { get; set; }

        #endregion

        #region Navigation Properties

        public virtual IList<AssessmentQuestion> AssessmentQuestions { get; set; } = new System.Collections.ObjectModel.ObservableCollection<AssessmentQuestion>();
        public virtual IList<AssessmentResult> AssessmentResults { get; set; } = new System.Collections.ObjectModel.ObservableCollection<AssessmentResult>();

        #endregion

        #region Rich Domain Methods (Trụ cột 3 — Business Logic in Entity)

        /// <summary>True khi đủ điều kiện phát hành (có câu hỏi, thời gian hợp lệ).</summary>
        public bool CanPublish() =>
            Status == AssessmentStatus.Draft
            && AssessmentQuestions.Count > 0;

        /// <summary>True khi đã phát hành và có thể bắt đầu.</summary>
        public bool CanStart() =>
            Status == AssessmentStatus.Published;

        /// <summary>True khi đang diễn ra nhưng đã quá hạn.</summary>
        public bool IsOverdue() =>
            EndTime.HasValue
            && DateTime.Now > EndTime.Value
            && Status == AssessmentStatus.InProgress;

        /// <summary>
        /// Kiểm tra điều kiện tự động phê duyệt (Trụ cột 1).
        /// Nếu đúng → Published. Nếu không → PendingApproval.
        /// </summary>
        public bool MeetsAutoApprovalCriteria() =>
            AssessmentQuestions.Count >= 5
            && DurationMinutes >= 15
            && MaxScore > 0
            && (StartTime == null || StartTime > DateTime.Now);

        /// <summary>
        /// TASK 3 — Tương đương OnSaving() của XPO trong XAF EF Core.
        /// Gọi từ AutoApprovalController.ObjectSpace_Committing.
        ///
        /// Logic bán tự động:
        ///   Nếu ≥20 câu hỏi VÀ đã có file đáp án → Published ngay (không cần Admin)
        ///   Nếu ≥5 câu hỏi, ≥15 phút               → PendingApproval (Admin hậu kiểm)
        ///   Còn lại                                 → Giữ Draft
        /// </summary>
        /// <returns>Thông báo để hiển thị cho Giảng viên, rỗng nếu không thay đổi.</returns>
        public string TryAutoApprove()
        {
            if (Status != AssessmentStatus.Draft && Status != AssessmentStatus.PendingApproval)
                return string.Empty; // Only auto-approve from Draft or PendingApproval

            // Điều kiện MẠNH: ≥20 câu hỏi VÀ có file đáp án → Published ngay
            if (AssessmentQuestions.Count >= 20 && HasAnswerFile)
            {
                Status       = AssessmentStatus.Published;
                PublishedDate = DateTime.Now;
                return $"✅ TỰ ĐỘNG PHÊ DUYỆT: Bài kiểm tra đủ điều kiện mạnh " +
                       $"({AssessmentQuestions.Count} câu + file đáp án) → Phát hành ngay!";
            }

            // Điều kiện CƠ BẢN: ≥5 câu, ≥15 phút → Chờ Admin hậu kiểm
            if (AssessmentQuestions.Count >= 5 && DurationMinutes >= 15 && MaxScore > 0)
            {
                Status = AssessmentStatus.PendingApproval;
                return $"⏳ ĐANG CHỜ DUYỆT: Bài thi đủ điều kiện cơ bản. " +
                       "Admin sẽ xem xét và phê duyệt sớm. " +
                       "(Thêm ≥20 câu hỏi + file đáp án để tự động phê duyệt hoàn toàn)";
            }

            // Chưa đủ điều kiện
            return string.Empty;
        }

        #endregion
    }
}
