using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.Questionnaires
{
    public class QuestionnaireAnswer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty;

        public int QuestionnaireId { get; set; }
        public int? NextPageNumber { get; set; }
        public virtual Questionnaire Questionnaire { get; set; } = null!;
    }
}