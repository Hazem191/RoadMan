using Microsoft.AspNetCore.Mvc;

namespace RoadMan.Controllers.Services
{
    public class ServiceTracksController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
