using Microsoft.AspNetCore.Mvc;

namespace CleanSync.WebApp.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            //if (HttpContext.Session.GetString("AccessToken") == null)
            //    return RedirectToAction("Login", "Account");

            return View();
        }
    }
}
