using Todo_list.ViewModels;

namespace Todo_list.Services
{
    public class AuthService : IAuthService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private HttpContext HttpContext => _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("HttpContext n'est pas disponible");

        public bool Login(LoginVM vm)
        {
            if (vm.Username == "admin" && vm.Password == "admin")
            {
                HttpContext.Session.SetString("isAuth", "true");
                HttpContext.Session.SetString("username", vm.Username);
                return true;
            }

            return false;
        }

        public void Logout()
        {
            HttpContext.Session.Remove("isAuth");
        }

        public bool IsAuthenticated()
        {
            return HttpContext.Session.GetString("isAuth") == "true";
        }

        
    }
}