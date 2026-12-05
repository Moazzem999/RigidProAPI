using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RigidProAPI.Services.Interfaces;

namespace RigidProAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController(IDashboardService dashboardService) : ControllerBase
    {
        private readonly IDashboardService dashboardService = dashboardService;

        [HttpGet("GetEmployeeCount")]
        public async Task<IActionResult> GetEmployeeCount()
        {
            var result = await dashboardService.GetEmployeeCount();
            return Ok(result);
        }

        [HttpGet("GetScheduledTaskCount")]
        public async Task<IActionResult> GetScheduledTaskCount()
        {
            var result = await dashboardService.GetScheduledTaskCount();
            return Ok(result);
        }
    }
}
