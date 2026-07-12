using CheritableApi_CleanArch_CQRS.Application.Commands;
using CheritableApi_CleanArch_CQRS.Application.Queries;
using CheritableApi_CleanArch_CQRS.Core.Request;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CheritableApi_CleanArch_CQRS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController(IMediator mediator, IWebHostEnvironment environment) : ControllerBase
    {
        private readonly IMediator mediator = mediator;
        private readonly IWebHostEnvironment environment = environment;
        private readonly string ImagePath = $"{environment.WebRootPath}/images/members";

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var query = new GetAllMembersQuery();

            var result = await mediator.Send(query);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ResponseCache(Duration = 120, Location = ResponseCacheLocation.Any)]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var query = new GetByIdMemberQuery(id);

            var result = await mediator.Send(query);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(CreateMemberRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new AddMemberCommand(request, ImagePath);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, CreateMemberRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new UpdateMemberCommand(id, request, ImagePath);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> RemoveAsync(int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new DeleteMemeberCommand(id);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return Ok(result);
        }
    }
}
