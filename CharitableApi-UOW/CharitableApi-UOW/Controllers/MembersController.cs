using AutoMapper;
using CharitableApi_Simple.DTOs.Request;
using CharitableApi_Simple.DTOs.Response;
using CharitableApi_Simple.Models;
using CharitableApi_UOW.DataService.Repositories.Interfaces;
using CharitableApi_UOW.Entities.DbSets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CharitableApi_UOW.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController(IUnitOfWork unitOfWork, IMapper mapper) : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork = unitOfWork;
        private readonly IMapper mapper = mapper;

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var member = await unitOfWork.Members.All();

            var memberDto = mapper.Map<IEnumerable<MemberDetails>>(member);

            return Ok(memberDto);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var member = await unitOfWork.Members.GetById(id);

            var memberDto = mapper.Map<MemberDetails>(member);

            return Ok(memberDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(MemberRequest request)
        {
            var member = mapper.Map<Member>(request);

            await unitOfWork.Members.Add(member);
            await unitOfWork.CompleteAsync();

            return Ok(request);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, MemberRequest request)
        {
            var member = mapper.Map<Member>(request);
            member.Id = id;

            unitOfWork.Members.Update(member);
            await unitOfWork.CompleteAsync();

            return Ok(request);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var member = await unitOfWork.Members.GetById(id);

            unitOfWork.Members.Delete(member);
            await unitOfWork.CompleteAsync();

            return Ok(member);
        }
    }
}
