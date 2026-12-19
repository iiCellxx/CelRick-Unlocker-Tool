namespace CelRickUnlockerTool.Services
{
    public interface IThemeService
    {
        bool IsDarkTheme { get; }
        void SetDarkTheme();
        void SetLightTheme();
        void ToggleTheme();
    }
}
