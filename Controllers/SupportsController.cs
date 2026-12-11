using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RigidProAPI.Dtos.Support;
using RigidProAPI.Services.Interfaces;

namespace RigidProAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SupportsController(ISupportService supportService) : ControllerBase
    {
        private readonly ISupportService supportService = supportService;

        [Authorize(Policy = "SuperAdminOnly")]
        [HttpGet("GetAllForAdmin")]
        public async Task<IActionResult> GetAllForAdmin([FromQuery] SupportSearchDto searchDto)
        {
            var result = await supportService.GetAllForAdmin(searchDto);
            return Ok(result);
        }

        [HttpGet("GetAllForUser")]
        public async Task<IActionResult> GetAllForUser([FromQuery] SupportSearchDto searchDto)
        {
            var result = await supportService.GetAllForUser(searchDto);
            return Ok(result);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await supportService.GetById(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromForm] SupportRequestDto dto)
        {
            var result = await supportService.Create(dto);
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromForm] SupportRequestDto dto)
        {
            var result = await supportService.Update(dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await supportService.Delete(id);
            return Ok(result);
        }
    }
}
