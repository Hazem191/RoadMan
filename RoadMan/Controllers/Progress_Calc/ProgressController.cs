using Microsoft.AspNetCore.Mvc;

namespace RoadMan.Controllers.Progress_Calc
{
    public class ProgressController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
