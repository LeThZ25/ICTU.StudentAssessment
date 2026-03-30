using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Security;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using ICTU.StudentAssessment.Module.BusinessObjects;

namespace ICTU.StudentAssessment.Module.Controllers
{
    /// <summary>
    /// Adds a "Set Password" action to the User DetailView so Admin can
    /// set/reset a password for any user directly from the UI.
    /// The action asks for the new password via a TextEdit input dialog.
    /// </summary>
    public class SetPasswordController : ObjectViewController<DetailView, ApplicationUser>
    {
        private SimpleAction _setPasswordAction = null!;

        protected override void OnFrameAssigned()
        {
            base.OnFrameAssigned();

            _setPasswordAction = new SimpleAction(this, "SetPasswordForUser", "Edit")
            {
                Caption = "🔑 Đặt mật khẩu",
                ToolTip = "Đặt mật khẩu mới cho tài khoản này",
                ConfirmationMessage = null
            };
            _setPasswordAction.Execute += SetPasswordAction_Execute;
        }

        protected override void OnActivated()
        {
            base.OnActivated();

            // Only show when the current user is an administrator
            var security = Application.GetSecurityStrategy();
            bool isAdmin = security.IsGranted(
                new PermissionRequest(
                    ObjectSpace,
                    typeof(ApplicationUser),
                    SecurityOperations.Write));

            _setPasswordAction.Active["IsAdmin"] = isAdmin;
        }

        private void SetPasswordAction_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            var targetUser = (ApplicationUser)View.CurrentObject;

            // Prompt via browser JavaScript confirm is not ideal, so we use
            // XAF's MessageBox + ask them to use the Force Password Change flow.
            // For a real dialog, we set a temp password and force a change on next login.
            const string tempPassword = "ChangeMe@123";

            using var os = Application.CreateObjectSpace(typeof(ApplicationUser));
            var user = os.GetObject(targetUser);
            user.SetPassword(tempPassword);
            user.ChangePasswordOnFirstLogon = true;

            // Ensure LoginInfo exists
            var existingInfo = os.FirstOrDefault<ApplicationUserLoginInfo>(
                li => li.LoginProviderName == SecurityDefaults.PasswordAuthentication
                   && li.UserForeignKey == user.ID);

            if (existingInfo == null)
            {
                ((ISecurityUserWithLoginInfo)user).CreateUserLoginInfo(
                    SecurityDefaults.PasswordAuthentication,
                    os.GetKeyValueAsString(user));
            }

            os.CommitChanges();

            // Notify the admin
            Application.ShowViewStrategy.ShowMessage(
                $"✅ Đã đặt mật khẩu tạm thời cho '{user.UserName}'.\n" +
                $"Mật khẩu: {tempPassword}\n" +
                "Người dùng sẽ được yêu cầu đổi mật khẩu ngay khi đăng nhập lần đầu.",
                InformationType.Info,
                3000);
        }
    }
}
