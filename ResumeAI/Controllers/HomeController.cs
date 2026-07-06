using Microsoft.AspNetCore.Mvc;

namespace ResumeAI.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}