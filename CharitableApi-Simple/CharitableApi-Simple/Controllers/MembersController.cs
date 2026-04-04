using CharitableApi_Simple.DTOs.Request;
using CharitableApi_Simple.MappingProfile;
using CharitableApi_Simple.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CharitableApi_Simple.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController(IMemberService memberService) : ControllerBase
    {
        private readonly IMemberService memberService = memberService;

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var members = await memberService.GetAll();

            var membersDto = members.Select(MemberMapping.MapToDto).ToList();

            return Ok(membersDto);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var member = await memberService.GetById(id);

            if (member is null)
                return NotFound();

            var memberDto = MemberMapping.MapToDto(member);

            return Ok(memberDto);
        }

        [HttpPost]
        public async Task<IActionResult> Create(MemberRequest MemberRequest)
        {
            var member = MemberMapping.MapToEntity(MemberRequest);

            await memberService.Add(member);

            return Ok(MemberRequest);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromForm] MemberRequest MemberRequest)
        {
            var result = MemberMapping.MapToEntity(MemberRequest);
            result.Id = id;

            memberService.Update(result);

            return Ok(MemberRequest);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var member = await memberService.GetById(id);

            if (member is null)
                return NotFound();

            memberService.Delete(member);

            return Ok(MemberMapping.MapToDto(member));
        }
    }
}
