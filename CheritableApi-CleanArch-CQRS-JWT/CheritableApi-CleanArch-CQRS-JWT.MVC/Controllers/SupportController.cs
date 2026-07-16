using CheritableApi_CleanArch_CQRS_JWT.Application.Commands;
using CheritableApi_CleanArch_CQRS_JWT.Application.Queries;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CheritableApi_CleanArch_CQRS_JWT.MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SupportController(IMediator mediator) : Controller
    {
        private readonly IMediator mediator = mediator;
        public async Task<IActionResult> Index()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var query = new GetAllSupportQuery();

            var result = await mediator.Send(query);

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SupportRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var command = new AddSupportCommand(request);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var query = new GetByIdSupportQuery(id);
            var result = await mediator.Send(query);

            SupportRequest viewModel = new()
            {
                BenefitName = result.BenefitName,
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SupportRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new UpdateSupportCommand(id, request);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new DeleteSupportCommand(id);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }
    }
}
