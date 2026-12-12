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

        [HttpGet("GetPendingApprovalTaskCount")]
        public async Task<IActionResult> GetPendingApprovalTaskCount()
        {
            var result = await dashboardService.GetPendingApprovalTaskCount();
            return Ok(result);
        }

        [HttpGet("GetApprovedTaskCount")]
        public async Task<IActionResult> GetApprovedTaskCount()
        {
            var result = await dashboardService.GetApprovedTaskCount();
            return Ok(result);
        }

        [HttpGet("GetRejectedTaskCount")]
        public async Task<IActionResult> GetRejectedTaskCount()
        {
            var result = await dashboardService.GetRejectedTaskCount();
            return Ok(result);
        }

        [HttpGet("GetCompletedTaskCount")]
        public async Task<IActionResult> GetCompletedTaskCount()
        {
            var result = await dashboardService.GetCompletedTaskCount();
            return Ok(result);
        }
    }
}
