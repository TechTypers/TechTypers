using System;
using System.Windows;
using TechTypers.Models;

namespace TechTypers.Services
{
    public class ThemeManager
    {
        private const string DarkThemePath = "Resources/DarkTheme.xaml";
        private const string LightThemePath = "Resources/LightTheme.xaml";

        public ThemeSetting CurrentTheme { get; private set; } = ThemeSetting.Dark;

        public void ApplyTheme(ThemeSetting theme)
        {
            CurrentTheme = theme;

            var app = Application.Current;
            if (app == null) return;

            app.Resources.MergedDictionaries.Clear();

            Uri themeUri = theme switch
            {
                ThemeSetting.Light => new Uri(LightThemePath, UriKind.Relative),
                ThemeSetting.Dark => new Uri(DarkThemePath, UriKind.Relative),
                ThemeSetting.FollowWindows => SystemParameters.HighContrast
                    ? new Uri(DarkThemePath, UriKind.Relative)
                    : new Uri(LightThemePath, UriKind.Relative),
                _ => new Uri(DarkThemePath, UriKind.Relative)
            };

            var dict = new ResourceDictionary { Source = themeUri };
            app.Resources.MergedDictionaries.Add(dict);
        }
    }
}