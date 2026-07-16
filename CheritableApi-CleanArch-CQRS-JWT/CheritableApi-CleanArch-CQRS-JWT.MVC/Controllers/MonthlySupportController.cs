using CheritableApi_CleanArch_CQRS_JW.Application.Commands;
using CheritableApi_CleanArch_CQRS_JWT.Application.Commands;
using CheritableApi_CleanArch_CQRS_JWT.Application.Queries;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CheritableApi_CleanArch_CQRS_JWT.MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MonthlySupportController(IMediator mediator) : Controller
    {
        private readonly IMediator mediator = mediator;
        public async Task<IActionResult> Index()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var query = new GetAllMonthlySupportQuery();

            var result = await mediator.Send(query);

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var querySupports = new GetAllSupportQuery();
            var resultSupports = await mediator.Send(querySupports);

            MonthlySupportRequest viewModel = new()
            {
                Supports = resultSupports,
                Months = Enum.GetValues<Month>().Cast<Month>(),
                Year = DateTime.UtcNow.Year,
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MonthlySupportRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var command = new AddMonthlySupportCommand(request);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var querySupports = new GetAllSupportQuery();
            var resultSupports = await mediator.Send(querySupports);

            MonthlySupportRequest viewModel = new()
            {
                Supports = resultSupports,
                Months = Enum.GetValues<Month>().Cast<Month>(),
                Year = DateTime.UtcNow.Year,
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MonthlySupportRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new UpdateMonthlySupportCommand(id, request);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new DeleteMonthlySupportCommand(id);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }
    }
}
