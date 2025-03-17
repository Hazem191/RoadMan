
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RoadMan.Controllers.Admins
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminsController : ControllerBase
    {
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return Ok("Admin Working");
        }
    }
}
