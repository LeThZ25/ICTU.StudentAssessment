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
	[ImageName("BO_Audit_ChangeHistory")]
	[XafDisplayName("Phân công giảng dạy")]
	public class CourseAssignment : BaseObject
	{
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

		[System.ComponentModel.DataAnnotations.Required]
		[XafDisplayName("Học kỳ")]
		[Browsable(false)]
		public virtual Guid SemesterId { get; set; }

		public virtual Semester Semester { get; set; } = null!;

		[StringLength(20)]
		[XafDisplayName("Nhóm lớp")]
		public virtual string? ClassGroup { get; set; }

		[XafDisplayName("Sĩ số tối đa")]
		public virtual int MaxStudents { get; set; }

		[StringLength(50)]
		[XafDisplayName("Phòng học")]
		public virtual string? Classroom { get; set; }

		[StringLength(200)]
		[XafDisplayName("Lịch học")]
		[VisibleInListView(false)]
		public virtual string? Schedule { get; set; }

		[XafDisplayName("Ngày tạo")]
		[ModelDefault("AllowEdit", "False")]
		[VisibleInListView(false)]
		public virtual DateTime CreatedDate { get; set; } = DateTime.Now;
	}
}