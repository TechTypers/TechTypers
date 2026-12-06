using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using TechTypers.Models;

namespace TechTypers.Services
{
    public class StatsService
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

        public StatsService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var folder = Path.Combine(appData, "TechTypers");
            Directory.CreateDirectory(folder);
            _filePath = Path.Combine(folder, "TechTypersData.json");
        }

        public async Task<UserProgress> LoadAsync()
        {
            if (!File.Exists(_filePath))
                return new UserProgress();

            try
            {
                var json = await File.ReadAllTextAsync(_filePath);
                return JsonSerializer.Deserialize<UserProgress>(json) ?? new UserProgress();
            }
            catch
            {
                return new UserProgress();
            }
        }

        public async Task SaveAsync(UserProgress progress)
        {
            var json = JsonSerializer.Serialize(progress, _options);
            await File.WriteAllTextAsync(_filePath, json);
        }

        public void UpdateBestLearnResult(UserProgress progress, int lessonId, SessionResult newResult)
        {
            if (!progress.BestLearnResults.TryGetValue(lessonId, out var existing) ||
                newResult.Wpm > existing.Wpm ||
                (Math.Abs(newResult.Wpm - existing.Wpm) < 0.1 && newResult.Accuracy > existing.Accuracy))
            {
                newResult.IsNewBest = true;
                progress.BestLearnResults[lessonId] = newResult;
            }
        }

        public void UpdateBestTestResult(UserProgress progress, Stage stage, SessionResult newResult)
        {
            if (!progress.BestTestResults.TryGetValue(stage, out var existing) ||
                newResult.Wpm > existing.Wpm ||
                (Math.Abs(newResult.Wpm - existing.Wpm) < 0.1 && newResult.Accuracy > existing.Accuracy))
            {
                newResult.IsNewBest = true;
                progress.BestTestResults[stage] = newResult;
            }
        }

        public void UpdateGameHighScore(UserProgress progress, string key, GameResult newResult)
        {
            if (!progress.GameHighScores.TryGetValue(key, out var existing) ||
                newResult.Score > existing.Score)
            {
                newResult.IsNewBest = true;
                progress.GameHighScores[key] = newResult;
            }
        }
    }
}