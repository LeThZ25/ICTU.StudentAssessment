using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ICTU.StudentAssessment.Module.BusinessObjects
{
	[DefaultClassOptions]
	[NavigationItem("Academic")]
	[DefaultProperty(nameof(CourseName))]
	[ImageName("BO_List")]
	[XafDisplayName("Học phần")]
	public class Course : BaseObject
	{
		[System.ComponentModel.DataAnnotations.Required]
		[StringLength(20)]
		[XafDisplayName("Mã học phần")]
		public virtual string CourseCode { get; set; } = "";

		[System.ComponentModel.DataAnnotations.Required]
		[StringLength(200)]
		[XafDisplayName("Tên học phần")]
		public virtual string CourseName { get; set; } = "";

		[XafDisplayName("Số tín chỉ")]
		public virtual int Credits { get; set; }

		[XafDisplayName("Số giờ lý thuyết")]
		public virtual int TheoryHours { get; set; }

		[XafDisplayName("Số giờ thực hành")]
		public virtual int PracticeHours { get; set; }

		[XafDisplayName("Mô tả")]
		[FieldSize(FieldSizeAttribute.Unlimited)]
		[VisibleInListView(false)]
		public virtual string? Description { get; set; }

		[StringLength(500)]
		[XafDisplayName("Học phần tiên quyết")]
		[VisibleInListView(false)]
		public virtual string? PrerequisiteCourses { get; set; }

		[XafDisplayName("Hình thức đào tạo mặc định")]
		public virtual LearningModeType DefaultLearningMode { get; set; }

		[XafDisplayName("Đang hoạt động")]
		public virtual bool IsActive { get; set; } = true;

		[XafDisplayName("Ngày tạo")]
		[ModelDefault("AllowEdit", "False")]
		[VisibleInListView(false)]
		public virtual DateTime CreatedDate { get; set; } = DateTime.Now;
		public virtual IList<CourseAssignment> CourseAssignments { get; set; } = new System.Collections.ObjectModel.ObservableCollection<CourseAssignment>();
		public virtual IList<Enrollment> Enrollments { get; set; } = new System.Collections.ObjectModel.ObservableCollection<Enrollment>();
		public virtual IList<Assessment> Assessments { get; set; } = new System.Collections.ObjectModel.ObservableCollection<Assessment>();
		public virtual IList<QuestionBank> QuestionBanks { get; set; } = new System.Collections.ObjectModel.ObservableCollection<QuestionBank>();
	}
}