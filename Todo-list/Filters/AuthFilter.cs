using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Todo_list.Services;

namespace Todo_list.Filters
{
    public class AuthFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            // Get auth service from DI
            var authService = context.HttpContext.RequestServices
                .GetService<IAuthService>();

            // Check if authenticated
            if (authService != null && !authService.IsAuthenticated())
            {
                context.Result = new RedirectResult("/Login");
            }
        }
    }
}