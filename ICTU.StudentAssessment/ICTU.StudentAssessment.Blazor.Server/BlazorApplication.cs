using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Blazor;

namespace ICTU.StudentAssessment.Blazor.Server
{
    /// <summary>
    /// Custom Blazor Application class.
    /// </summary>
    public class StudentAssessmentBlazorApplication : BlazorApplication
    {
        public StudentAssessmentBlazorApplication()
        {
            ApplicationName = "ICTU Student Assessment System";
            CheckCompatibilityType = DevExpress.ExpressApp.CheckCompatibilityType.DatabaseSchema;
            DatabaseVersionMismatch += StudentAssessmentBlazorApplication_DatabaseVersionMismatch;
        }

        protected override void OnSetupStarted()
        {
            base.OnSetupStarted();
#if DEBUG
            // Auto-update schema in development
            if (System.Diagnostics.Debugger.IsAttached &&
                CheckCompatibilityType == CheckCompatibilityType.DatabaseSchema)
            {
                DatabaseUpdateMode = DatabaseUpdateMode.UpdateDatabaseAlways;
            }
#endif
        }

        private void StudentAssessmentBlazorApplication_DatabaseVersionMismatch(
            object? sender, DatabaseVersionMismatchEventArgs e)
        {
#if EASYTEST || DEBUG
            e.Updater.Update();
            e.Handled = true;
#else
            if (System.Diagnostics.Debugger.IsAttached)
            {
                e.Updater.Update();
                e.Handled = true;
            }
            else
            {
                string message = "The application cannot connect to the specified database, " +
                    "because the database doesn't exist, its version is older " +
                    "than that of the application or its schema does not match " +
                    "the ORM data model structure.";
                throw new InvalidOperationException(message);
            }
#endif
        }
    }
}
