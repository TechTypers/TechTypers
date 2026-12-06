namespace TechTypers.Models
{
    public class TypingStats
    {
        public int CorrectChars { get; set; }
        public int IncorrectChars { get; set; }
        public double TimeElapsedSeconds { get; set; }
        public int WordsCompleted { get; set; }

        public int TotalChars => CorrectChars + IncorrectChars;

        public double Accuracy => TotalChars == 0 ? 100.0 : (CorrectChars * 100.0) / TotalChars;
    }
}