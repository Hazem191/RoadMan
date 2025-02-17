using Microsoft.AspNetCore.Mvc;

namespace RoadMan.Controllers
{
    public class RecommendationsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
