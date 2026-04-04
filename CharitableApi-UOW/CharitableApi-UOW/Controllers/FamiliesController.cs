using AutoMapper;
using CharitableApi_Simple.DTOs.Request;
using CharitableApi_Simple.DTOs.Response;
using CharitableApi_UOW.DataService.Repositories.Interfaces;
using CharitableApi_UOW.Entities.DbSets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CharitableApi_UOW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FamiliesController(IUnitOfWork unitOfWork, IMapper mapper) : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork = unitOfWork;
        private readonly IMapper mapper = mapper;

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var family = await unitOfWork.Families.All();

            var familyDto = mapper.Map<IEnumerable<FamilyDetails>>(family);

            return Ok(familyDto);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var family = await unitOfWork.Families.GetById(id);

            var familyDto = mapper.Map<FamilyDetails>(family);

            return Ok(familyDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(FamilyRequest request)
        {
            var family = mapper.Map<Family>(request);

            await unitOfWork.Families.Add(family);
            await unitOfWork.CompleteAsync();

            return Ok(request);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, FamilyRequest request)
        {
            var family = mapper.Map<Family>(request);
            family.Id = id;

            unitOfWork.Families.Update(family);
            await unitOfWork.CompleteAsync();

            return Ok(request);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var family = await unitOfWork.Families.GetById(id);

            unitOfWork.Families.Delete(family);
            await unitOfWork.CompleteAsync();

            return Ok(family);
        }
    }
}
