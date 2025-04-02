using System.ComponentModel.DataAnnotations;

namespace RoadMan.Models.Questionnaires
{
    public class Questionnaire
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty;

        public QuestionType QuestionType { get; set; }

        public virtual ICollection<QuestionnaireAnswer> QuestionnaireAnswers { get; set; } = [];
    }

    public enum QuestionType
    {
        Purpose = 1,
        Field = 2,
        Language = 3,
        ContentType = 4
    }

    public enum Purpose
    {
        Skill = 1,
        Job = 2
    }

    public enum Language
    {
        English = 1,
        Arabic = 2
    }

    public enum ContentType
    {
        Visual = 1,
        Interactive = 2,
        Textual = 3
    }
}