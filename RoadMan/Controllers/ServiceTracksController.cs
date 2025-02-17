using Microsoft.AspNetCore.Mvc;

namespace RoadMan.Controllers
{
    public class ServiceTracksController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
