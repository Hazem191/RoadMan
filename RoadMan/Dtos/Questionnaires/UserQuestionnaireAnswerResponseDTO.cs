namespace RoadMan.Dtos.Questionnaires
{
    public class UserQuestionnaireAnswerResponseDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int QuestionnaireId { get; set; }
        public int? QuestionnaireAnswerId { get; set; } // قابل لأن يكون null
        public string AnswerText { get; set; } = string.Empty;
        public string QuestionText { get; set; } = string.Empty;
    }
}
