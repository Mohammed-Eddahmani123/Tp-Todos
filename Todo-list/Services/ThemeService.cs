namespace Todo_list.Services
{
    public class ThemeService : IThemeService
    {
        private readonly ICookieService cookie;
        private const string key = "Theme";
        private const string DEFAULT_THEME = "light";

        public ThemeService(ICookieService cookieService)
        {
            cookie = cookieService;
        }

        public string GetCurrentTheme()
        {
            return cookie.GetCookie(key) ?? DEFAULT_THEME;
        }

        public void ToggleTheme()
        {
            string currentTheme = GetCurrentTheme();
            string newTheme = currentTheme == "light" ? "dark" : "light";
            SetTheme(newTheme);
        }

        public void SetTheme(string theme)
        {
            if (theme != "light" && theme != "dark")
            {
                throw new ArgumentException("Theme must be 'light' or 'dark'");
            }

            cookie.SetCookie(key, theme, expireDays: 30);
        }
    }
}