using TechTypers.Models;

namespace TechTypers.Services
{
    public class WpmCalculator
    {
        public double CalculateWpm(int correctChars, double timeElapsedSeconds)
        {
            if (timeElapsedSeconds <= 0) return 0;

            double minutes = timeElapsedSeconds / 60.0;
            return (correctChars / 5.0) / minutes;
        }

        public double CalculateAccuracy(int correctChars, int totalChars)
        {
            if (totalChars == 0) return 100.0;
            return (correctChars * 100.0) / totalChars;
        }

        public SessionResult BuildResult(TypingStats stats)
        {
            return new SessionResult
            {
                Wpm = CalculateWpm(stats.CorrectChars, stats.TimeElapsedSeconds),
                Accuracy = stats.Accuracy,
                Errors = stats.IncorrectChars,
                TimeTakenSeconds = stats.TimeElapsedSeconds,
                WordsCompleted = stats.WordsCompleted
            };
        }
    }
}