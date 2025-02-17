using Microsoft.AspNetCore.Mvc;

namespace RoadMan.Controllers
{
    public class UserTracksController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
