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
	[ImageName("BO_Resume")]
	[XafDisplayName("Đăng ký môn học")]
	public class Enrollment : BaseObject
	{
		[System.ComponentModel.DataAnnotations.Required]
		[XafDisplayName("Sinh viên")]
		[Browsable(false)]
		public virtual Guid StudentId { get; set; }

		public virtual Student Student { get; set; } = null!;

		[System.ComponentModel.DataAnnotations.Required]
		[XafDisplayName("Học phần")]
		[Browsable(false)]
		public virtual Guid CourseId { get; set; }

		public virtual Course Course { get; set; } = null!;

		[System.ComponentModel.DataAnnotations.Required]
		[XafDisplayName("Học kỳ")]
		[Browsable(false)]
		public virtual Guid SemesterId { get; set; }

		public virtual Semester Semester { get; set; } = null!;

		[XafDisplayName("Trạng thái")]
		public virtual EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

		[XafDisplayName("Ngày đăng ký")]
		[ModelDefault("AllowEdit", "False")]
		public virtual DateTime EnrollmentDate { get; set; } = DateTime.Now;

		[XafDisplayName("Điểm tổng kết")]
		[ModelDefault("AllowEdit", "False")]
		public virtual float FinalGrade { get; set; }

		[StringLength(10)]
		[XafDisplayName("Xếp loại")]
		[ModelDefault("AllowEdit", "False")]
		public virtual string? GradeClassification { get; set; }

		[XafDisplayName("Ghi chú")]
		[FieldSize(FieldSizeAttribute.Unlimited)]
		[VisibleInListView(false)]
		public virtual string? Notes { get; set; }
	}
}