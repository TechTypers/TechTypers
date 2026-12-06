namespace TechTypers.Models
{
    public class SessionResult
    {
        public double Wpm { get; set; }
        public double Accuracy { get; set; }
        public int Errors { get; set; }
        public double TimeTakenSeconds { get; set; }
        public int WordsCompleted { get; set; }
        public bool IsNewBest { get; set; }
    }
}