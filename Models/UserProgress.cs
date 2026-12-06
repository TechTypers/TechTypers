using System.Collections.Generic;

namespace TechTypers.Models
{
    public class UserProgress
    {
        public List<int> CompletedLessonIds { get; set; } = new();
        public Dictionary<int, SessionResult> BestLearnResults { get; set; } = new();
        public Dictionary<Stage, SessionResult> BestTestResults { get; set; } = new();
        public Dictionary<string, GameResult> GameHighScores { get; set; } = new();
    }
}