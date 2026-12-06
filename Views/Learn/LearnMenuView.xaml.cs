using System.Windows;
using System.Windows.Controls;
using TechTypers.Services;

namespace TechTypers.Views.Learn
{
    public partial class LearnMenuView : Page
    {
        private readonly LessonManager _lessonManager = new();

        public LearnMenuView()
        {
            InitializeComponent();
            LessonsList.ItemsSource = _lessonManager.GetAllLessons();
        }

        private void Lesson_Click(object sender, RoutedEventArgs e)
        {
            // Placeholder navigation
        }
    }
}