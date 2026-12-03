using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RigidProAPI.Dtos.SecurityManu;
using RigidProAPI.Services.Interfaces;
using RigidProAPI.Shared.Services;

namespace RigidProAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SecurityManuController(ISecurityManuService securityManuService, ICurrentUserService currentUserService) : ControllerBase
    {
        private readonly ISecurityManuService securityManuService = securityManuService;
        private readonly ICurrentUserService currentUserService = currentUserService;

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll([FromQuery] SecurityManuSearchDto searchDto)
        {
            var result = await securityManuService.GetAll(searchDto);
            return Ok(result);
        }

        [HttpGet("GetAllParentMenus")]
        public async Task<IActionResult> GetAllParentMenus()
        {
            var result = await securityManuService.GetAllParentMenus();
            return Ok(result);
        }

        [HttpGet("GetAllSecurityManus")]
        public async Task<IActionResult> GetAllSecurityManus()
        {
            var result = await securityManuService.GetAllSecurityManus();
            return Ok(result);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await securityManuService.GetById(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SecurityManuRequestDto dto)
        {
            if (!currentUserService.IsSuperAdmin)
                return Forbid();

            var result = await securityManuService.Create(dto);
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] SecurityManuRequestDto dto)
        {
            if (!currentUserService.IsSuperAdmin)
                return Forbid();

            var result = await securityManuService.Update(dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            if (!currentUserService.IsSuperAdmin)
                return Forbid();

            var result = await securityManuService.Delete(id);
            return Ok(result);
        }
    }
}
