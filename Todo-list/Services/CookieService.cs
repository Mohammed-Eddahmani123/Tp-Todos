namespace Todo_list.Services
{
    public class CookieService : ICookieService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CookieService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetCookie(string key)
        {
            return _httpContextAccessor.HttpContext?.Request.Cookies[key];
        }

        public void SetCookie(string key, string value, int? expireDays = 30)
        {
            var options = new CookieOptions
            {
                Expires = expireDays.HasValue ? DateTime.Now.AddDays(expireDays.Value) : null,
                HttpOnly = true,
                Secure = true, 
                SameSite = SameSiteMode.Lax
            };

            _httpContextAccessor.HttpContext?.Response.Cookies.Append(key, value, options);
        }

        public void DeleteCookie(string key)
        {
            _httpContextAccessor.HttpContext?.Response.Cookies.Delete(key);
        }
    }
}