using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RigidProAPI.Dtos.Attendance;
using RigidProAPI.Dtos.Common;
using RigidProAPI.Services.Interfaces;

namespace RigidProAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController(IAttendanceService attendanceService) : ControllerBase
    {
        private readonly IAttendanceService attendanceService = attendanceService;

        [HttpGet("mapping-profiles")]
        public async Task<IActionResult> GetMappingProfiles()
        {
            var result = await attendanceService.GetMappingProfiles();
            return Ok(result);
        }

        [HttpPost("mapping-profiles")]
        public async Task<IActionResult> CreateMappingProfile([FromBody] AttendanceMappingProfileRequestDto dto)
        {
            var result = await attendanceService.CreateMappingProfile(dto);
            return Ok(result);
        }

        [HttpPut("mapping-profiles")]
        public async Task<IActionResult> UpdateMappingProfile([FromBody] AttendanceMappingProfileRequestDto dto)
        {
            var result = await attendanceService.UpdateMappingProfile(dto);
            return Ok(result);
        }

        [HttpDelete("mapping-profiles/{id}")]
        public async Task<IActionResult> DeleteMappingProfile(long id)
        {
            var result = await attendanceService.DeleteMappingProfile(id);
            return Ok(result);
        }

        [HttpPost("import/preview")]
        public async Task<IActionResult> PreviewImport([FromForm] AttendanceImportPreviewRequestDto dto)
        {
            var result = await attendanceService.PreviewImport(dto);
            return Ok(result);
        }

        [HttpPost("import")]
        public async Task<IActionResult> Import([FromForm] AttendanceImportRequestDto dto)
        {
            var result = await attendanceService.ImportAttendance(dto);
            return Ok(result);
        }

        [HttpGet("daily")]
        public async Task<IActionResult> GetDaily([FromQuery] DailyAttendanceSearchDto searchDto)
        {
            var result = await attendanceService.GetDailyAttendance(searchDto);
            return Ok(result);
        }

        [HttpPut("daily/{id}")]
        public async Task<IActionResult> OverrideDaily(long id, [FromBody] DailyAttendanceOverrideDto dto)
        {
            var result = await attendanceService.OverrideDailyAttendance(id, dto);
            return Ok(result);
        }

        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs([FromQuery] AttendanceLogSearchDto searchDto)
        {
            var result = await attendanceService.GetLogs(searchDto);
            return Ok(result);
        }

        [HttpGet("imports")]
        public async Task<IActionResult> GetImportBatches([FromQuery] PaginationDto pagination)
        {
            var result = await attendanceService.GetImportBatches(pagination);
            return Ok(result);
        }
    }
}
