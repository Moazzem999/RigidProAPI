using RigidProAPI.Dtos.User;
using RigidProAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RigidProAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IUsersService userService) : ControllerBase
    {
        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers([FromQuery] UserSearchDto searchDto)
        {
            var result = await userService.GetAllUsers(searchDto);
            return Ok(result);
        }

        [HttpGet("GetAllUsers/{companyId}")]
        public async Task<IActionResult> GetAllUsers(long companyId)
        {
            var result = await userService.GetAllUsers(companyId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UserRequestDto dto)
        {
            var data = await userService.Create(dto);
            return Ok(data);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] UserRequestDto dto)
        {
            var result = await userService.Update(dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await userService.Delete(id);
            return Ok(result);
        }

        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto dto)
        {
            var result = await userService.ChangePassword(dto);
            return Ok(result);
        }

        [HttpPut("UpdateProfilePhoto")]
        public async Task<IActionResult> UpdateProfilePhoto([FromForm] UpdateProfilePhotoRequestDto dto)
        {
            var result = await userService.UpdateProfilePhoto(dto);
            return Ok(result);
        }

        [HttpGet("GetUserInfo")]
        public async Task<IActionResult> GetUserInfo()
        {
            var result = await userService.GetUserInfo();
            return Ok(result);
        }
    }
}
