using ICTU.StudentAssessment.Module.BusinessObjects;
using System.Text.Json;

namespace ICTU.StudentAssessment.Module.Services
{
    /// <summary>
    /// Service chấm điểm tự động cho câu hỏi trắc nghiệm (EF Core version).
    /// Auto-grades MCQ, TrueFalse, FillInTheBlank questions.
    /// </summary>
    public class AutoGradeService
    {
        /// <summary>
        /// Chấm tự động cho một kết quả bài kiểm tra.
        /// </summary>
        public void AutoGradeResult(AssessmentResult result)
        {
            if (result.Assessment == null || string.IsNullOrEmpty(result.AnswersJson)) return;

            float autoScore = 0;
            int correctCount = 0;
            int totalAnswered = 0;

            try
            {
                var answers = JsonSerializer.Deserialize<Dictionary<string, string>>(
                    result.AnswersJson) ?? new Dictionary<string, string>();

                foreach (var aq in result.Assessment.AssessmentQuestions)
                {
                    var question = aq.QuestionBank;
                    if (question == null) continue;

                    var questionId = aq.ID.ToString();
                    if (!answers.TryGetValue(questionId, out var studentAnswer)) continue;
                    if (string.IsNullOrWhiteSpace(studentAnswer)) continue;

                    totalAnswered++;

                    // Only auto-grade objective questions
                    if (question.QuestionType == QuestionType.MultipleChoice
                        || question.QuestionType == QuestionType.TrueFalse
                        || question.QuestionType == QuestionType.FillInTheBlank)
                    {
                        if (IsAnswerCorrect(studentAnswer, question.CorrectAnswer, question.QuestionType))
                        {
                            autoScore += aq.Points;
                            correctCount++;
                        }
                    }
                }
            }
            catch (JsonException)
            {
                // Invalid JSON — skip auto-grading
            }

            result.AutoGradedScore = autoScore;
            result.CorrectAnswers = correctCount;
            result.TotalAnswered = totalAnswered;
            result.Score = autoScore;
            result.GradingStatus = HasSubjectiveQuestions(result.Assessment)
                ? GradingStatus.AutoGraded
                : GradingStatus.Reviewed;
        }

        /// <summary>
        /// So sánh đáp án sinh viên với đáp án đúng.
        /// </summary>
        private bool IsAnswerCorrect(string studentAnswer, string? correctAnswer, QuestionType type)
        {
            if (string.IsNullOrEmpty(correctAnswer)) return false;

            return type switch
            {
                QuestionType.MultipleChoice =>
                    studentAnswer.Trim().Equals(correctAnswer.Trim(), StringComparison.OrdinalIgnoreCase),
                QuestionType.TrueFalse =>
                    studentAnswer.Trim().Equals(correctAnswer.Trim(), StringComparison.OrdinalIgnoreCase),
                QuestionType.FillInTheBlank =>
                    correctAnswer.Split('|')
                        .Any(ans => ans.Trim().Equals(studentAnswer.Trim(), StringComparison.OrdinalIgnoreCase)),
                _ => false
            };
        }

        /// <summary>
        /// Kiểm tra xem bài kiểm tra có câu hỏi tự luận không.
        /// </summary>
        private bool HasSubjectiveQuestions(Assessment assessment)
        {
            return assessment.AssessmentQuestions.Any(aq =>
                aq.QuestionBank != null &&
                (aq.QuestionBank.QuestionType == QuestionType.Essay
                || aq.QuestionBank.QuestionType == QuestionType.ShortAnswer));
        }

        /// <summary>
        /// Hoàn tất chấm tay — cập nhật điểm tổng.
        /// </summary>
        public void FinalizeManualGrading(AssessmentResult result)
        {
            result.Score = result.AutoGradedScore + result.ManualGradedScore;
            result.GradingStatus = GradingStatus.ManuallyGraded;
            result.GradedAt = DateTime.Now;
        }

        /// <summary>
        /// Xếp loại điểm theo thang điểm Việt Nam.
        /// </summary>
        public static string ClassifyGrade(float score, float maxScore)
        {
            if (maxScore <= 0) return "N/A";
            float percent = (score / maxScore) * 100;

            return percent switch
            {
                >= 95 => "A+ (Xuất sắc)",
                >= 85 => "A (Giỏi)",
                >= 80 => "B+ (Khá giỏi)",
                >= 70 => "B (Khá)",
                >= 65 => "C+ (Trung bình khá)",
                >= 55 => "C (Trung bình)",
                >= 50 => "D+ (Trung bình yếu)",
                >= 40 => "D (Yếu)",
                _ => "F (Không đạt)"
            };
        }
    }
}
