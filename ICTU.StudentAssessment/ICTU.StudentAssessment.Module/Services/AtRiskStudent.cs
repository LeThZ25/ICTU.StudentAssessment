namespace ICTU.StudentAssessment.Module.Services
{
    /// <summary>
    /// DTO representing a student identified as at-risk by AI analysis.
    /// </summary>
    public class AtRiskStudent
    {
        public string StudentName { get; set; } = "";
        public string StudentCode { get; set; } = "";
        public float Score { get; set; }
        public float MaxScore { get; set; }
        public float ScorePercent => MaxScore > 0 ? Score / MaxScore * 100 : 0;

        /// <summary>AI-generated explanation of why this student is at risk.</summary>
        public string RiskReason { get; set; } = "";

        /// <summary>AI-generated recommendation for the lecturer.</summary>
        public string Recommendation { get; set; } = "";

        public string RiskLevel => ScorePercent switch
        {
            < 30 => "🔴 Nguy cơ cao",
            < 50 => "🟠 Nguy cơ trung bình",
            _    => "🟡 Cần theo dõi"
        };
    }
}
