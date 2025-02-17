using Microsoft.AspNetCore.Mvc;

namespace RoadMan.Controllers
{
    public class NotificationsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
