using Todo_list.ViewModels;

namespace Todo_list.Services
{
    public interface IAuthService
    {
        bool Login(LoginVM vm);
        void Logout();
        bool IsAuthenticated();

    }
}