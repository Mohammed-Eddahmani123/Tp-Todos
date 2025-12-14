using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Todo_list.Controllers
{
    public class AuthController : Controller
    {

        //Solution Traditionnelle
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            if (HttpContext.Session.GetString("username") == null)
            {
                //arrêter l'exécution de l'action en cours et effectuer la redirection
                context.Result = new RedirectResult("/Login");
            }
        }
    }
}