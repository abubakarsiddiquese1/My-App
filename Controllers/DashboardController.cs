using Microsoft.AspNetCore.Mvc;

namespace My_App.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}