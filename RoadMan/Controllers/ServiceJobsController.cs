using Microsoft.AspNetCore.Mvc;

namespace RoadMan.Controllers
{
    public class ServiceJobsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
