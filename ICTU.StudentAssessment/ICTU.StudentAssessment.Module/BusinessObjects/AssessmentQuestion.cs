using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ICTU.StudentAssessment.Module.BusinessObjects
{
    /// <summary>
    /// Câu hỏi trong bài kiểm tra - links QuestionBank → Assessment
    /// </summary>
    [DefaultClassOptions]
    [NavigationItem("Assessments")]
    [ImageName("BO_List")]
    [XafDisplayName("Câu hỏi trong đề")]
    public class AssessmentQuestion : BaseObject
    {
        [System.ComponentModel.DataAnnotations.Required]
        [XafDisplayName("Bài kiểm tra")]
        public virtual Guid AssessmentId { get; set; }
        public virtual Assessment Assessment { get; set; } = null!;

        [System.ComponentModel.DataAnnotations.Required]
        [XafDisplayName("Câu hỏi")]
        public virtual Guid QuestionBankId { get; set; }
        public virtual QuestionBank QuestionBank { get; set; } = null!;

        [XafDisplayName("Thứ tự")]
        public virtual int OrderIndex { get; set; }

        [XafDisplayName("Điểm")]
        public virtual float Points { get; set; } = 1.0f;
    }
}
