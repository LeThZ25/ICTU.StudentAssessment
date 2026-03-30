using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using System.ComponentModel;

namespace ICTU.StudentAssessment.Module.BusinessObjects
{
    /// <summary>
    /// Non-persistent placeholder object that puts "Dashboard" into
    /// the XAF left-side navigation menu.
    /// When its ListView activates, DashboardNavigationController
    /// immediately redirects the browser to /lecturerdashboard.
    /// </summary>
    [DomainComponent]
    [DefaultClassOptions]
    [NavigationItem("Dashboard")]
    [XafDisplayName("Dashboard")]
    [ImageName("ArrowRight")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public class DashboardNavigationItem : NonPersistentBaseObject
    {
        [XafDisplayName("Tên")]
        public string Name { get; set; } = "Trang tổng quan";
    }
}
