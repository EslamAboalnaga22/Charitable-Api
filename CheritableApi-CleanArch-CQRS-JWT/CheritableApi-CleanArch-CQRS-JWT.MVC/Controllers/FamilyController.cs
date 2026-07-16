using CheritableApi_CleanArch_CQRS_JWT.Application.Commands;
using CheritableApi_CleanArch_CQRS_JWT.Application.Queries;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CheritableApi_CleanArch_CQRS_JWT.MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class FamilyController(IMediator mediator) : Controller
    {
        private readonly IMediator mediator = mediator;
        public async Task<IActionResult> Index()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var query = new GetAllFamilyQuery();

            var result = await mediator.Send(query);

            return View(result);
        }

        //[HttpGet]
        //public async Task<IActionResult> Details(int id)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    var query = new GetByIdFamilyQuery(id);

        //    var result = await mediator.Send(query);

        //    return Ok(result);
        //}

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateFamilyRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var command = new AddFamilyCommand(request);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {

            var query = new GetByIdFamilyQuery(id);

            var result = await mediator.Send(query);

            UpdateFamilyRequest viewModel = new()
            {
                Name = result.Name,
                //Photo = result.Image
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateFamilyRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new UpdateFamilyCommand(id, request);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new DeleteFamilyCommand(id);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }
    }
}
