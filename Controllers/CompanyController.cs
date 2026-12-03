using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RigidProAPI.Dtos.Company;
using RigidProAPI.Services.Interfaces;

namespace RigidProAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController(ICompanyService companyService) : ControllerBase
    {
        private readonly ICompanyService companyService = companyService;

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll([FromQuery] CompanySearchDto searchDto)
        {
            var result = await companyService.GetAll(searchDto);
            return Ok(result);
        }

        [HttpGet("GetAllCompanies")]
        public async Task<IActionResult> GetAllCompanies()
        {
            var result = await companyService.GetAllCompanies();
            return Ok(result);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await companyService.GetById(id);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CompanyRequestDto dto)
        {
            var result = await companyService.Create(dto);
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] CompanyRequestDto dto)
        {
            var result = await companyService.Update(dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await companyService.Delete(id);
            return Ok(result);
        }
    }
}
