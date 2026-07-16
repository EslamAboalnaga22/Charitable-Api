using CheritableApi_CleanArch_CQRS_JWT.Application.Commands;
using CheritableApi_CleanArch_CQRS_JWT.Application.Queries;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CheritableApi_CleanArch_CQRS_JWT.MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MonthlyRecordController(IMediator mediator) : Controller
    {
        private readonly IMediator mediator = mediator;
        public async Task<IActionResult> Index()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var query = new GetAllMonthlyRecordQuery();

            var result = await mediator.Send(query);

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetMemberWithLetters(string letters)
        {
            var query = new FilterNamesWithLettersQuery(letters);
            var result = await mediator.Send(query);

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetMemberAfterFilter(string name)
        {
            var query = new FilterNamesInPageQuery(name);
            var result = await mediator.Send(query);

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var queryUsers = new GetAllUsersQuery();
            var resultUsers = await mediator.Send(queryUsers);

            var queryMonthlyRecord = new GetAllMonthlyRecordQuery();
            var resultMonthlyRecord = await mediator.Send(queryMonthlyRecord);

            //var paidMonths = resultMonthlyRecord.

            MonthlyRecordRequest viewModel = new()
            {
                Members = resultUsers,
                Months = Enum.GetValues<Month>().Cast<Month>(),
                Year = 2026,
                Amount = 100
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MonthlyRecordRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var command = new AddMonthlyRecordCommand(request);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetMemberMonthes(int id)
        {
            var query = new GetMemberMonthesQuery(id);
            var result = await mediator.Send(query);

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var queryUsers = new GetAllUsersQuery();
            var resultUsers = await mediator.Send(queryUsers);

            var queryMonthlyRecord = new GetByIdMonthlyRecordQuery(id);
            var resultMonthlyRecord = await mediator.Send(queryMonthlyRecord);

            MonthlyRecordRequest viewModel = new()
            {
                Members = resultUsers,
                MemberId = resultMonthlyRecord.MemberId,
                //Months = Enum.GetValues<Month>().Cast<Month>(),
                Month = Enum.Parse<Month>(resultMonthlyRecord.Month),
                Year = 2026,
                Amount = 100
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MonthlyRecordRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new UpdateMonthlyRecordCommand(id, request);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new DeleteMonthlyRecordCommand(id);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }
    }
}
