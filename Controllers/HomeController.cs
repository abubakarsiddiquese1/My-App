using Microsoft.AspNetCore.Mvc;

namespace My_App.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}