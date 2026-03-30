using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ICTU.StudentAssessment.Module.BusinessObjects
{
	[DefaultClassOptions]
	[NavigationItem("Personnel")]
	[DefaultProperty(nameof(FullName))]
	[ImageName("BO_Person")]
	[XafDisplayName("Sinh viên")]
	public class Student : BaseObject
	{
		[System.ComponentModel.DataAnnotations.Required]
		[StringLength(20)]
		[XafDisplayName("Mã sinh viên")]
		public virtual string StudentCode { get; set; } = "";

		[System.ComponentModel.DataAnnotations.Required]
		[StringLength(100)]
		[XafDisplayName("Họ và tên")]
		public virtual string FullName { get; set; } = "";

		[StringLength(150)]
		[XafDisplayName("Email")]
		public virtual string? Email { get; set; }

		[StringLength(20)]
		[XafDisplayName("Số điện thoại")]
		public virtual string? Phone { get; set; }

		[StringLength(20)]
		[XafDisplayName("Lớp")]
		public virtual string? ClassName { get; set; }

		[XafDisplayName("Năm nhập học")]
		public virtual int YearOfAdmission { get; set; }

		[XafDisplayName("Ngày sinh")]
		public virtual DateTime? DateOfBirth { get; set; }

		[StringLength(10)]
		[XafDisplayName("Giới tính")]
		public virtual string? Gender { get; set; }

		[XafDisplayName("Đang hoạt động")]
		public virtual bool IsActive { get; set; } = true;

		[XafDisplayName("Ngày tạo")]
		[ModelDefault("AllowEdit", "False")]
		[VisibleInListView(false)]
		public virtual DateTime CreatedDate { get; set; } = DateTime.Now;

		[XafDisplayName("Ghi chú")]
		[FieldSize(FieldSizeAttribute.Unlimited)]
		[VisibleInListView(false)]
		public virtual string? Notes { get; set; }

		// Navigation properties
		public virtual IList<Enrollment> Enrollments { get; set; } = new System.Collections.ObjectModel.ObservableCollection<Enrollment>();

		public virtual IList<AssessmentResult> AssessmentResults { get; set; } = new System.Collections.ObjectModel.ObservableCollection<AssessmentResult>();
	}
}