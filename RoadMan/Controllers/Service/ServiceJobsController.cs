using Microsoft.AspNetCore.Mvc;

namespace RoadMan.Controllers.Services
{
    public class ServiceJobsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
