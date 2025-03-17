using Microsoft.AspNetCore.Mvc;

namespace RoadMan.Controllers.Services
{
    public class ExternalServicesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
