using CheritableApi_CleanArch_CQRS.Application.Commands;
using CheritableApi_CleanArch_CQRS.Application.Queries;
using CheritableApi_CleanArch_CQRS.Core.Request;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace CheritableApi_CleanArch_CQRS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MonthlyRecordsController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator mediator = mediator;
        private static DateTime _recoveryTime = DateTime.UtcNow;

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            //throw new Exception("Eslam");
            if (_recoveryTime > DateTime.UtcNow)
                throw new Exception("Service Not Available");

            if (_recoveryTime < DateTime.UtcNow && Random.Shared.Next(1, 4) == 1)
            {
                _recoveryTime = DateTime.UtcNow.AddSeconds(60);
            }
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var query = new GetAllMonthlyRecordQuery();

            var result = await mediator.Send(query);

            //return Ok(result);
            return StatusCode(500, new { Message = "Service Not Available Monthlty Record" });
        }

        [HttpGet("{id:int}")]
        [OutputCache(PolicyName = "MonthlyRecordDetailsPolicy")]
        //[OutputCache(Duration = 60)]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var query = new GetByIdMonthlyRecordQuery(id);

            var result = await mediator.Send(query);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(MonthlyRecordRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new AddMonthlyRecordCommand(request);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, MonthlyRecordRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new UpdateMonthlyRecordCommand(id, request);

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

            var command = new DeleteMonthlyRecordCommand(id);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return Ok(result);
        }
    }
}
