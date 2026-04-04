using CharitableApi_Simple.DTOs.Request;
using CharitableApi_Simple.MappingProfile;
using CharitableApi_Simple.Services;
using Microsoft.AspNetCore.Mvc;

namespace CharitableApi_Simple.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FamiliesController(IFamilyService familyService) : ControllerBase
    {
        private readonly IFamilyService familyService = familyService;

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var families = await familyService.GetAll();

            var familiesDto = families.Select(FamilyMapping.MapToDto).ToList();

            return Ok(familiesDto);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var family = await familyService.GetById(id);

            if (family is null)
                return NotFound();

            var familyDto = FamilyMapping.MapToDto(family);

            return Ok(familyDto);
        }

        [HttpPost]
        public async Task<IActionResult> Create(FamilyRequest FamilyRequest)
        {
            var family = FamilyMapping.MapToEntity(FamilyRequest);

            await familyService.Add(family);

            return Ok(FamilyMapping.MapToDto(family));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromForm] FamilyRequest FamilyRequest)
        {
            var result = FamilyMapping.MapToEntity(FamilyRequest);
            result.Id = id;

            familyService.Update(result);

            return Ok(FamilyMapping.MapToDto(result));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var family = await familyService.GetById(id);

            if (family is null)
                return NotFound();

            familyService.Delete(family);

            return Ok(FamilyMapping.MapToDto(family));
        }
    }
}
