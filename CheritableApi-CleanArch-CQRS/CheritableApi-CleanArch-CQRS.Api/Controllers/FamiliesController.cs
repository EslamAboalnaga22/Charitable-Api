using CheritableApi_CleanArch_CQRS.Application.Commands;
using CheritableApi_CleanArch_CQRS.Application.Queries;
using CheritableApi_CleanArch_CQRS.Core.Request;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CheritableApi_CleanArch_CQRS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FamiliesController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator mediator = mediator;

        [EnableRateLimiting("SlidingWindowPolicy")]
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var query = new GetAllFamilyQuery();

            var result = await mediator.Send(query);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        //[RequestTimeout(500)]
        //[RequestTimeout("LessThanOneSecond")]
        public async Task<IActionResult> GetByIdAsync(CancellationToken cancellationToken,int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var query = new GetByIdFamilyQuery(id);

            var result = await mediator.Send(query);

            return Ok(result);
            //return result.Map<IActionResult>(
            //    onSuccess: result => Ok(result),
            //    onFailure: error => BadRequest(error.Message)
            //);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromForm]CreateFamilyRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new AddFamilyCommand(request);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromForm] UpdateFamilyRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new UpdateFamilyCommand(id, request);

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

            var command = new DeleteFamilyCommand(id);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return Ok(result);
        }
        [HttpDelete("ClearCacheFamilyHybrid/{id:int}")]
        public async Task<IActionResult> ClearCacheAsync(int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new ClearCacheFamilyCommand(id);

            var result = await mediator.Send(command);

            if (!result)
                return BadRequest();

            return Ok(result);
        }
    }
}
