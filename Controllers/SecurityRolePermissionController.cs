using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RigidProAPI.Dtos.SecurityRolePermission;
using RigidProAPI.Services.Interfaces;

namespace RigidProAPI.Controllers
{
    [Authorize(Policy = "SuperAdminOnly")]
    [Route("api/[controller]")]
    [ApiController]
    public class SecurityRolePermissionController(ISecurityRolePermissionService securityRolePermissionService) : ControllerBase
    {
        private readonly ISecurityRolePermissionService securityRolePermissionService = securityRolePermissionService;

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll([FromQuery] SecurityRolePermissionSearchDto searchDto)
        {
            var result = await securityRolePermissionService.GetAll(searchDto);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("GetAll/{companyId}/{roleId}")]
        public async Task<IActionResult> GetAll(long companyId, long roleId)
        {
            var result = await securityRolePermissionService.GetAll(companyId, roleId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] List<SecurityRolePermissionRequestDto> dtos)
        {
            var result = await securityRolePermissionService.Create(dtos);
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] List<SecurityRolePermissionRequestDto> dtos)
        {
            var result = await securityRolePermissionService.Update(dtos);
            return Ok(result);
        }
    }
}
