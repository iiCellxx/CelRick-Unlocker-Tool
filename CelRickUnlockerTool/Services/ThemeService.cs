using System;
using System.Windows;

namespace CelRickUnlockerTool.Services
{
    public class ThemeService : IThemeService
    {
        public bool IsDarkTheme { get; private set; } = true;

        public void SetDarkTheme()
        {
            ApplyTheme("Resources/Themes/DarkTheme.xaml");
            IsDarkTheme = true;
        }

        public void SetLightTheme()
        {
            ApplyTheme("Resources/Themes/LightTheme.xaml");
            IsDarkTheme = false;
        }

        public void ToggleTheme()
        {
            if (IsDarkTheme)
                SetLightTheme();
            else
                SetDarkTheme();
        }

        private void ApplyTheme(string themePath)
        {
            var app = Application.Current;
            if (app == null) return;

            var dict = new ResourceDictionary
            {
                Source = new Uri(themePath, UriKind.Relative)
            };

            var styles = new ResourceDictionary
            {
                Source = new Uri("Resources/Styles.xaml", UriKind.Relative)
            };

            app.Resources.MergedDictionaries.Clear();
            app.Resources.MergedDictionaries.Add(dict);
            app.Resources.MergedDictionaries.Add(styles);
        }
    }
}
