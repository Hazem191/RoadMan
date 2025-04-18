using RoadMan.Models.Questionnaires;

namespace RoadMan.Dtos.Questionnaires
{
    public class QuestionnaireWithAnswersDTO
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public int SortOrder { get; set; }
        public int PageNumber { get; set; }
        public int NextPageNumber { get; set; }
        public QuestionForm QuestionForm { get; set; }
        public List<QuestionnaireAnswerGetDTO> Answers { get; set; }
    }
}
