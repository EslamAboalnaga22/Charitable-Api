using CharitableApi_Simple.DTOs.Request;
using CharitableApi_Simple.MappingProfile;
using CharitableApi_Simple.Models;
using CharitableApi_Simple.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CharitableApi_Simple.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MonthlySupportsController(IAllService<MonthlySupport> monthlySupportService) : ControllerBase
    {
        private readonly IAllService<MonthlySupport> monthlySupportService = monthlySupportService;

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var monthlySupports = await monthlySupportService.GetAll();

            var monthlySupportsDto = monthlySupports.Select(MonthlySupportMapping.MapToDto).ToList();

            return Ok(monthlySupportsDto);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var monthlySupport = await monthlySupportService.GetById(id);

            if (monthlySupport is null)
                return NotFound();

            var monthlySupportDto = MonthlySupportMapping.MapToDto(monthlySupport);

            return Ok(monthlySupportDto);
        }

        [HttpPost]
        public async Task<IActionResult> Create(MonthlySupportRequest monthlySupportRequest)
        {
            var monthlySupport = MonthlySupportMapping.MapToEntity(monthlySupportRequest);

            await monthlySupportService.Add(monthlySupport);

            return Ok(monthlySupportRequest);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromForm] MonthlySupportRequest monthlySupportRequest)
        {
            var result = MonthlySupportMapping.MapToEntity(monthlySupportRequest);
            result.Id = id;

            monthlySupportService.Update(result);

            return Ok(monthlySupportRequest);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var monthlySupport = await monthlySupportService.GetById(id);

            if (monthlySupport is null)
                return NotFound();

            monthlySupportService.Delete(monthlySupport);

            return Ok(MonthlySupportMapping.MapToDto(monthlySupport));
        }
    }
}
