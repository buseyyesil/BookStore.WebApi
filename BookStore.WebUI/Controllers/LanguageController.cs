using Microsoft.AspNetCore.Mvc;

namespace BookStore.WebUI.Controllers
{
    public class LanguageController : Controller
    {
        public IActionResult ChangeLanguage(string lang)
        {
            Response.Cookies.Append("Language", lang, new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddYears(1)
            });

            // Geri döndür
            var referer = Request.Headers["Referer"].ToString();
            if (string.IsNullOrEmpty(referer))
            {
                return RedirectToAction("Index", "Admin");
            }

            return Redirect(referer);
        }
    }
}