using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RoadMan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return Ok("Admin Working");
        }
    }
}
