namespace Todo_list.Services
{
    public interface ICookieService
    {
        string GetCookie(string key);
        void SetCookie(string key, string value, int? expireDays = 30);
        void DeleteCookie(string key);
    }
}