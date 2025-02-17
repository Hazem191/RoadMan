using Microsoft.AspNetCore.Mvc;

namespace RoadMan.Controllers
{
    public class TracksController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
