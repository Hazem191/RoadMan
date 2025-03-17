namespace RoadMan.Dtos.Questionnaires
{
    public class QuestionnaireWithAnswersDTO
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public List<QuestionnaireAnswerGetDTO> Answers { get; set; }
    }
}
