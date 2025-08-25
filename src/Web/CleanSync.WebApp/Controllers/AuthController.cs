using Microsoft.AspNetCore.Mvc;

namespace CleanSync.WebApp.Controllers
{
    public class AuthController : Controller
    {
        // GET: /auth/external-callback
        [HttpGet("auth/external-callback")]
        public IActionResult ExternalCallback()
        {
            return View(); // Renders Views/Auth/ExternalCallback.cshtml
        }
    }
}
