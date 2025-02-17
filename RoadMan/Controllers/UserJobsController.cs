using Microsoft.AspNetCore.Mvc;

namespace RoadMan.Controllers
{
    public class UserJobsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
