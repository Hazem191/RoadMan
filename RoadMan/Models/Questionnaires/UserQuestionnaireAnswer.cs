using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.Questionnaires
{
    public class UserQuestionnaireAnswer
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public int QuestionnaireId { get; set; }

        // تخزين ID الإجابة المختارة
        public int? QuestionnaireAnswerId { get; set; }
        public User User { get; set; } = null!;
        public Questionnaire Questionnaire { get; set; } = null!;
        public QuestionnaireAnswer QuestionnaireAnswer { get; set; } = null!;
    }
}