using CheritableApi_CleanArch_CQRS_JWT.Application.Commands;
using CheritableApi_CleanArch_CQRS_JWT.Application.Queries;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWTApplication.Commands;
using CheritableApi_CleanArch_CQRS_JWTT.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CheritableApi_CleanArch_CQRS_JWT.MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DonationController(IMediator mediator) : Controller
    {
        private readonly IMediator mediator = mediator;
        public async Task<IActionResult> Index()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var query = new GetAllDonationQuery();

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
        public async Task<IActionResult> Create(Donation request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var command = new AddDonationCommand(request);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var query = new GetByIdDonationQuery(id);
            var result = await mediator.Send(query);

            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Donation request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new UpdateDonationCommand(id, request);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new DeleteDonationCommand(id);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }
    }
}
