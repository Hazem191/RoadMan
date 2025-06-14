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

        public int SortOrder { get; set; }
        public int PageNumber { get; set; }
        public bool LastPage { get; set; }
        public QuestionForm QuestionForm { get; set; }

        public virtual ICollection<QuestionnaireAnswer> QuestionnaireAnswers { get; set; } = [];
    }

    public record QuestionTypeResult(Purpose Purpose, Language? Language, ContentType? ContentType, Level Level, string Field);

    public enum QuestionForm
    {
        Flow = 1,
        CheckBox = 2,
        RadioButton = 3
    }

    public enum QuestionType
    {
        Purpose = 1,
        Field = 2,
        Language = 3,
        ContentType = 4,
        Level = 5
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

    public enum Level
    {
        Beginner = 1,
        Intermediate = 2,
        Advanced = 3
    }
}