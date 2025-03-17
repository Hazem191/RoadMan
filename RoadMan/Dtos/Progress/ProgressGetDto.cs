namespace RoadMan.Dtos.Progress
{
    public class ProgressGetDto
    {
        public int ProgressID { get; set; }
        public int UserID { get; set; }
        public bool CompletionStatus { get; set; }
        public int ProgressPercentage { get; set; }
    }
}
