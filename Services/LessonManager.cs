using System.Collections.Generic;
using System.Linq;
using TechTypers.Models;

namespace TechTypers.Services
{
    public class LessonManager
    {
        private readonly List<Lesson> _lessons;

        public LessonManager()
        {
            _lessons = BuildDefaultLessons();
        }

        public IReadOnlyList<Lesson> GetAllLessons() => _lessons;

        public void ApplyProgress(UserProgress progress)
        {
            foreach (var lesson in _lessons)
            {
                lesson.IsCompleted = progress.CompletedLessonIds.Contains(lesson.Id);
                lesson.IsUnlocked = lesson.Id == 1 ||
                                    progress.CompletedLessonIds.Contains(lesson.Id - 1);
            }
        }

        public void MarkCompleted(int lessonId, UserProgress progress)
        {
            if (!progress.CompletedLessonIds.Contains(lessonId))
                progress.CompletedLessonIds.Add(lessonId);

            ApplyProgress(progress);
        }

        private List<Lesson> BuildDefaultLessons()
        {
            return new List<Lesson>
            {
                new() { Id = 1,  Title = "ASDF JKL;",                  Stage = Stage.HomeRowFoundation, RequiredKeys = "asdfjkl;" },
                new() { Id = 2,  Title = "E + I",                      Stage = Stage.HomeRowFoundation, RequiredKeys = "asdfjkl;ei" },
                new() { Id = 3,  Title = "R + U",                      Stage = Stage.HomeRowFoundation, RequiredKeys = "asdfjkl;eiru" },
                new() { Id = 4,  Title = "T + Y",                      Stage = Stage.HomeRowFoundation, RequiredKeys = "asdfjkl;eiruty" },
                new() { Id = 5,  Title = "G + H",                      Stage = Stage.HomeRowFoundation, RequiredKeys = "asdfjkl;eirutygh" },
                new() { Id = 6,  Title = "Home Row Mastery",           Stage = Stage.HomeRowFoundation, RequiredKeys = "asdfghjkl;" },
                new() { Id = 7,  Title = "W + O",                      Stage = Stage.TopRow,            RequiredKeys = "asdfghjkl;wo" },
                new() { Id = 8,  Title = "Q + P",                      Stage = Stage.TopRow,            RequiredKeys = "asdfghjkl;woqp" },
                new() { Id = 9,  Title = "Top Row Review",             Stage = Stage.TopRow,            RequiredKeys = "qwertyuiop" },
                new() { Id = 10, Title = "V + M",                      Stage = Stage.BottomRow,         RequiredKeys = "qwertyuiopvm" },
                new() { Id = 11, Title = "C + ,",                      Stage = Stage.BottomRow,         RequiredKeys = "qwertyuiopvmc," },
                new() { Id = 12, Title = "X + .",                      Stage = Stage.BottomRow,         RequiredKeys = "qwertyuiopvmc,x." },
                new() { Id = 13, Title = "B + N",                      Stage = Stage.BottomRow,         RequiredKeys = "qwertyuiopvmc,x.bn" },
                new() { Id = 14, Title = "Z + /",                      Stage = Stage.BottomRow,         RequiredKeys = "qwertyuiopvmc,x.bnz/" },
                new() { Id = 15, Title = "Bottom Row Review",          Stage = Stage.BottomRow,         RequiredKeys = "zxcvbnm,./" },
                new() { Id = 16, Title = "Full Keyboard Revision",     Stage = Stage.CompleteAlphabet,  RequiredKeys = "abcdefghijklmnopqrstuvwxyz" },
                new() { Id = 17, Title = "Easy Letter Combinations",   Stage = Stage.CompleteAlphabet,  RequiredKeys = "abcdefghijklmnopqrstuvwxyz" }
            };
        }
    }
}