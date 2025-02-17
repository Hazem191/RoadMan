using Microsoft.AspNetCore.Mvc;

namespace RoadMan.Controllers
{
    public class ExternalServicesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
