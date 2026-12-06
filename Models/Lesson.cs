namespace TechTypers.Models
{
    public enum Stage
    {
        HomeRowFoundation,
        TopRow,
        BottomRow,
        CompleteAlphabet
    }

    public class Lesson
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public Stage Stage { get; set; }
        public string RequiredKeys { get; set; } = string.Empty;
        public bool IsUnlocked { get; set; }
        public bool IsCompleted { get; set; }
    }
}