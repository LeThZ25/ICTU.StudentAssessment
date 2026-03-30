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
	[ImageName("BO_Employee")]
	[XafDisplayName("Giảng viên")]
	public class Lecturer : BaseObject
	{
		[System.ComponentModel.DataAnnotations.Required]
		[StringLength(20)]
		[XafDisplayName("Mã giảng viên")]
		public virtual string EmployeeCode { get; set; } = "";

		[System.ComponentModel.DataAnnotations.Required]
		[StringLength(100)]
		[XafDisplayName("Họ và tên")]
		public virtual string FullName { get; set; } = "";

		[System.ComponentModel.DataAnnotations.Required]
		[StringLength(150)]
		[XafDisplayName("Email")]
		public virtual string Email { get; set; } = "";

		[StringLength(20)]
		[XafDisplayName("Số điện thoại")]
		public virtual string? Phone { get; set; }

		[StringLength(100)]
		[XafDisplayName("Khoa / Bộ môn")]
		public virtual string? Department { get; set; }

		[StringLength(50)]
		[XafDisplayName("Chức danh")]
		public virtual string? Title { get; set; }

		[StringLength(50)]
		[XafDisplayName("Học vị")]
		public virtual string? Degree { get; set; }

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
		public virtual IList<CourseAssignment> CourseAssignments { get; set; } = new System.Collections.ObjectModel.ObservableCollection<CourseAssignment>();
		public virtual IList<Assessment> Assessments { get; set; } = new System.Collections.ObjectModel.ObservableCollection<Assessment>();
		public virtual IList<QuestionBank> QuestionBanks { get; set; } = new System.Collections.ObjectModel.ObservableCollection<QuestionBank>();
	}
}