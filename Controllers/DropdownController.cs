using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RigidProAPI.Services.Interfaces;

namespace RigidProAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DropdownController(IDropdownService dropdownService) : ControllerBase
    {
        private readonly IDropdownService dropdownService = dropdownService;

        [HttpGet("GetAllMaritalStatus")]
        public async Task<IActionResult> GetAllMaritalStatus()
        {
            var result = await dropdownService.GetAllMaritalStatus();
            return Ok(result);
        }

        [HttpGet("GetAllReligion")]
        public async Task<IActionResult> GetAllReligion()
        {
            var result = await dropdownService.GetAllReligion();
            return Ok(result);
        }

        [HttpGet("GetAllTaskStatus")]
        public async Task<IActionResult> GetAllTaskStatus()
        {
            var result = await dropdownService.GetAllTaskStatus();
            return Ok(result);
        }

        [HttpGet("GetAllSupportTicketStatus")]
        public async Task<IActionResult> GetAllSupportTicketStatus()
        {
            var result = await dropdownService.GetAllSupportTicketStatus();
            return Ok(result);
        }

        [HttpGet("GetAllAttendanceStatus")]
        public async Task<IActionResult> GetAllAttendanceStatus()
        {
            var result = await dropdownService.GetAllAttendanceStatus();
            return Ok(result);
        }
    }
}
