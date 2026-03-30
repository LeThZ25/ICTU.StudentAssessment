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
	[DefaultProperty(nameof(SemesterName))]
	[ImageName("BO_Scheduler")]
	[XafDisplayName("Học kỳ")]
	public class Semester : BaseObject
	{
		[System.ComponentModel.DataAnnotations.Required]
		[StringLength(50)]
		[XafDisplayName("Tên học kỳ")]
		public virtual string SemesterName { get; set; } = "";

		[XafDisplayName("Năm học")]
		public virtual int Year { get; set; }

		[XafDisplayName("Học kỳ thứ")]
		public virtual int SemesterNumber { get; set; }

		[System.ComponentModel.DataAnnotations.Required]
		[XafDisplayName("Ngày bắt đầu")]
		public virtual DateTime StartDate { get; set; }

		[System.ComponentModel.DataAnnotations.Required]
		[XafDisplayName("Ngày kết thúc")]
		public virtual DateTime EndDate { get; set; }

		[XafDisplayName("Đang hoạt động")]
		public virtual bool IsActive { get; set; }

		// Navigation properties
		public virtual IList<CourseAssignment> CourseAssignments { get; set; } = new System.Collections.ObjectModel.ObservableCollection<CourseAssignment>();

		public virtual IList<Enrollment> Enrollments { get; set; } = new System.Collections.ObjectModel.ObservableCollection<Enrollment>();
	}
}