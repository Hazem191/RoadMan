namespace RoadMan.Dtos.Ai
{
    public class AnalyzeAnswersGetDto
    {
        public int UserID { get; set; }
        public List<string> Answers { get; set; }
        public string AIRecommendation { get; set; }
    }
}
