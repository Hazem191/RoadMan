using Microsoft.AspNetCore.Mvc;

namespace RoadMan.Controllers
{
    public class ProgressController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
