using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RigidProAPI.Dtos.EmployeeKpi;
using RigidProAPI.Services.Interfaces;

namespace RigidProAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeKpiController(IEmployeeKpiService employeeKpiService) : ControllerBase
    {
        private readonly IEmployeeKpiService employeeKpiService = employeeKpiService;

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll([FromQuery] EmployeeKpiSearchDto searchDto)
        {
            var result = await employeeKpiService.GetAll(searchDto);
            return Ok(result);
        }

        [HttpGet("GetByEmployeeId/{employeeId}")]
        public async Task<IActionResult> GetByEmployeeId(
            long employeeId,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate)
        {
            var result = await employeeKpiService.GetByEmployeeId(employeeId, fromDate, toDate);
            return Ok(result);
        }
    }
}
