using Microsoft.AspNetCore.Mvc;
using Todo_list.Services;
using Todo_list.ViewModels;

namespace Todo_list.Controllers
{
    public class UserController : Controller
    {
        IAuthService auth;

        public UserController(IAuthService auth)
        {
            this.auth = auth;
        }

        [Route("/Login")]
        public IActionResult Login()
        {
  
            if (auth.IsAuthenticated())
            {
                return RedirectToAction("Index", "Todos");
            }

            return View();
        }

        [HttpPost]
        [Route("/Login")]
        public IActionResult Login(LoginVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }


            if (auth.Login(vm))
            {
                return RedirectToAction("Index", "Todos");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password");
                return View(vm);
            }
        }

        [Route("/Logout")]
        public IActionResult Logout()
        {
            auth.Logout();
            return RedirectToAction("Login");
        }
    }
}