using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RigidProAPI.Dtos.Shift;
using RigidProAPI.Services.Interfaces;

namespace RigidProAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ShiftsController(IShiftService shiftService) : ControllerBase
    {
        private readonly IShiftService shiftService = shiftService;

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll([FromQuery] ShiftSearchDto searchDto)
        {
            var result = await shiftService.GetAll(searchDto);
            return Ok(result);
        }

        [HttpGet("GetAllActive")]
        public async Task<IActionResult> GetAllActive()
        {
            var result = await shiftService.GetAllActive();
            return Ok(result);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await shiftService.GetById(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ShiftRequestDto dto)
        {
            var result = await shiftService.Create(dto);
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] ShiftRequestDto dto)
        {
            var result = await shiftService.Update(dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await shiftService.Delete(id);
            return Ok(result);
        }
    }
}
