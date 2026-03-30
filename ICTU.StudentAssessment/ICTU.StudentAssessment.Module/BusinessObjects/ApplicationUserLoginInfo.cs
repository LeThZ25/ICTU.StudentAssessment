using DevExpress.ExpressApp;
using DevExpress.ExpressApp.ConditionalAppearance;
using DevExpress.ExpressApp.Security;
using DevExpress.Persistent.BaseImpl.EF;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace ICTU.StudentAssessment.Module.BusinessObjects
{
	[Table("PermissionPolicyUserLoginInfo")]
	public class ApplicationUserLoginInfo : BaseObject, ISecurityUserLoginInfo
	{
		public ApplicationUserLoginInfo() { }

		[Appearance("PasswordProvider", Enabled = false, Criteria = "!(IsNewObject(this)) and LoginProviderName == '" + SecurityDefaults.PasswordAuthentication + "'", Context = "DetailView")]
		public virtual string LoginProviderName { get; set; } = string.Empty;

		[Appearance("PasswordProviderUserKey", Enabled = false, Criteria = "!(IsNewObject(this)) and LoginProviderName == '" + SecurityDefaults.PasswordAuthentication + "'", Context = "DetailView")]
		public virtual string ProviderUserKey { get; set; } = string.Empty;

		[Browsable(false)]
		public virtual Guid UserForeignKey { get; set; }

		[System.ComponentModel.DataAnnotations.Required]
		[ForeignKey(nameof(UserForeignKey))]
		public virtual ApplicationUser User { get; set; } = null!;

		object ISecurityUserLoginInfo.User => User;
	}
}
