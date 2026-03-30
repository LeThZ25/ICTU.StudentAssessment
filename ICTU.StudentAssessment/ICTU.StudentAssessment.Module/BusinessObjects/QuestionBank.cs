using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ICTU.StudentAssessment.Module.BusinessObjects
{
	[DefaultClassOptions]
	[NavigationItem("Assessments")]
	[DefaultProperty(nameof(QuestionText))]
	[ImageName("BO_Note")]
	[XafDisplayName("Ngân hàng câu hỏi")]
	public class QuestionBank : BaseObject
	{
		#region Ownership

		[System.ComponentModel.DataAnnotations.Required]
		[XafDisplayName("Giảng viên")]
		[Browsable(false)]
		public virtual Guid LecturerId { get; set; }

		public virtual Lecturer Lecturer { get; set; } = null!;

		[System.ComponentModel.DataAnnotations.Required]
		[XafDisplayName("Học phần")]
		[Browsable(false)]
		public virtual Guid CourseId { get; set; }

		public virtual Course Course { get; set; } = null!;

		#endregion

		#region Question Content

		[System.ComponentModel.DataAnnotations.Required]
		[XafDisplayName("Nội dung câu hỏi")]
		[FieldSize(FieldSizeAttribute.Unlimited)]
		public virtual string QuestionText { get; set; } = "";

		[XafDisplayName("Loại câu hỏi")]
		public virtual QuestionType QuestionType { get; set; } = QuestionType.MultipleChoice;

		[XafDisplayName("Đáp án (JSON)")]
		[FieldSize(FieldSizeAttribute.Unlimited)]
		[VisibleInListView(false)]
		public virtual string? OptionsJson { get; set; }

		[XafDisplayName("Đáp án đúng")]
		[VisibleInListView(false)]
		public virtual string? CorrectAnswer { get; set; }

		[XafDisplayName("Giải thích")]
		[FieldSize(FieldSizeAttribute.Unlimited)]
		[VisibleInListView(false)]
		public virtual string? Explanation { get; set; }

		[XafDisplayName("File Đính Kèm (Ảnh/Document)")]
		public virtual FileData? AttachedFile { get; set; }

		#endregion

		#region Classification

		[XafDisplayName("Mức độ khó")]
		public virtual DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Medium;

		[StringLength(200)]
		[XafDisplayName("Chủ đề")]
		public virtual string? Topic { get; set; }

		[StringLength(100)]
		[XafDisplayName("Chương")]
		public virtual string? Chapter { get; set; }

		[StringLength(500)]
		[XafDisplayName("Chuẩn đầu ra")]
		[VisibleInListView(false)]
		public virtual string? LearningOutcome { get; set; }

		[StringLength(300)]
		[XafDisplayName("Tags")]
		public virtual string? Tags { get; set; }

		#endregion

		#region Metadata

		[XafDisplayName("Đang sử dụng")]
		public virtual bool IsActive { get; set; } = true;

		[XafDisplayName("Do AI tạo")]
		[ModelDefault("AllowEdit", "False")]
		public virtual bool IsAIGenerated { get; set; }

		[XafDisplayName("Ngày tạo")]
		[ModelDefault("AllowEdit", "False")]
		[VisibleInListView(false)]
		public virtual DateTime CreatedDate { get; set; } = DateTime.Now;

		[XafDisplayName("Số lần sử dụng")]
		[ModelDefault("AllowEdit", "False")]
		public virtual int TimesUsed { get; set; }

		#endregion

		public virtual IList<AssessmentQuestion> AssessmentQuestions { get; set; } = new System.Collections.ObjectModel.ObservableCollection<AssessmentQuestion>();
	}
}