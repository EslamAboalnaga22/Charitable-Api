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
    public class SupportsController(IAllService<Support> supportService) : ControllerBase
    {
        private readonly IAllService<Support> supportService = supportService;

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var supports = await supportService.GetAll();

            var supportsDto = supports.Select(SupportMapping.MapToDto).ToList();

            return Ok(supportsDto);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var support = await supportService.GetById(id);

            if (support is null)
                return NotFound();

            var supportDto = SupportMapping.MapToDto(support);

            return Ok(supportDto);
        }

        [HttpPost]
        public async Task<IActionResult> Create(SupportRequest supportRequest)
        {
            var support = SupportMapping.MapToEntity(supportRequest);

            await supportService.Add(support);

            return Ok(supportRequest);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromForm] SupportRequest supportRequest)
        {
            var result = SupportMapping.MapToEntity(supportRequest);
            result.Id = id;

            supportService.Update(result);

            return Ok(supportRequest);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var support = await supportService.GetById(id);

            if (support is null)
                return NotFound();

            supportService.Delete(support);

            return Ok(SupportMapping.MapToDto(support));
        }
    }
}
