namespace RoadMan.Dtos
{
    public class QuestionnaireWithAnswersDTO
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public List<QuestionnaireAnswerDTO> Answers { get; set; }
    }
}
