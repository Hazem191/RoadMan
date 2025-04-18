namespace RoadMan.Dtos.Questionnaires
{
    public class QuestionnaireAnswerGetDTO
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public int? NextPageNumber { get; set; }
    }
}