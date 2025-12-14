using Microsoft.AspNetCore.Mvc;
using Todo_list.Services;

namespace Todo_list.Controllers
{
    public class ThemeController : Controller
    {
        IThemeService _themeService;

        public ThemeController(IThemeService themeService)
        {
            _themeService = themeService;
        }

        [HttpPost]
        public IActionResult Toggle()
        {

            _themeService.ToggleTheme();


            string returnUrl = Request.Headers["Referer"].ToString();

            if (string.IsNullOrEmpty(returnUrl))
            {
                return RedirectToAction("Index", "Home");
            }

            return Redirect(returnUrl);
        }


        [HttpPost]
        public IActionResult SetTheme(string theme)
        {
            try
            {
                _themeService.SetTheme(theme);
                return Ok(new { success = true, theme }); //Ok() renvoie un status code 200 
                //new { } permet de creer un objet anonyme et de le renvoyer en JSON 
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }


        [HttpGet]
        public IActionResult GetTheme()
        {
            string theme = _themeService.GetCurrentTheme();
            return Ok(new { theme });
        }
    }

}