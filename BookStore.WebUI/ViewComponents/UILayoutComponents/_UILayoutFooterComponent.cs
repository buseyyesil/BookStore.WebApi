using Microsoft.AspNetCore.Mvc;

namespace BookStore.WebUI.ViewComponents.UILayoutComponents
{
    public class _UILayoutFooterComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}