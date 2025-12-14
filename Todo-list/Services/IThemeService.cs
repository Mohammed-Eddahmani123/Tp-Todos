namespace Todo_list.Services
{
    public interface IThemeService
    {
        string GetCurrentTheme();
        void ToggleTheme();
        void SetTheme(string theme);
    }
}