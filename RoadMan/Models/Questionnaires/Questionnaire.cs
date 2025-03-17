using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.Questionnaires
{
    public class Questionnaire
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty;

        public ICollection<QuestionnaireAnswer> QuestionnaireAnswers { get; set; } = [];
    }
}