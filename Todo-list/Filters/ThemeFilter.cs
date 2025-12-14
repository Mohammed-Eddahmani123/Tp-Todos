using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Todo_list.Services;

namespace Todo_list.Filters
{
    public class ThemeFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var controller = context.Controller as Controller;

            if (controller != null)
            {
                
                var themeService = context.HttpContext.RequestServices
                    .GetService<IThemeService>();

                if (themeService != null)
                {
                    
                    controller.ViewBag.Theme = themeService.GetCurrentTheme();
                }
            }

            base.OnActionExecuting(context);
        }
    }

}