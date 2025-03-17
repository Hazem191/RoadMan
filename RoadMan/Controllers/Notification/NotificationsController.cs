using Microsoft.AspNetCore.Mvc;

namespace RoadMan.Controllers.Notifications
{
    public class NotificationsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
