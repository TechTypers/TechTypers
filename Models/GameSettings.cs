namespace TechTypers.Models
{
    public enum Difficulty
    {
        Easy,
        Normal,
        Hard,
        Extreme
    }

    public class GameSettings
    {
        public Difficulty Difficulty { get; set; } = Difficulty.Normal;
        public int TimeLimitSeconds { get; set; } = 60;
        public bool ShowWpmMeter { get; set; } = true;
        public Stage Stage { get; set; }
        public int Lives { get; set; }

        public static int GetStartingLives(Stage stage) => stage switch
        {
            Stage.HomeRowFoundation => 10,
            Stage.TopRow => 7,
            Stage.BottomRow => 5,
            Stage.CompleteAlphabet => 3,
            _ => 5
        };
    }
}