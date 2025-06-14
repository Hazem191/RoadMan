namespace RoadMan.Dtos.Questionnaires
{
    public class QuestionnaireWithAnswersDTO
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public int SortOrder { get; set; }
        public int PageNumber { get; set; }
        public bool LastPage { get; set; }
        public string QuestionForm { get; set; }
        public List<QuestionnaireAnswerGetDTO> Answers { get; set; }
    }
}