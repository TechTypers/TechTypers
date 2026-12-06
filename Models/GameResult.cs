namespace TechTypers.Models
{
    public class GameResult
    {
        public int Score { get; set; }
        public int BestScore { get; set; }
        public double Accuracy { get; set; }
        public double TimeSurvivedSeconds { get; set; }
        public double Distance { get; set; }
        public bool IsNewBest { get; set; }
    }
}