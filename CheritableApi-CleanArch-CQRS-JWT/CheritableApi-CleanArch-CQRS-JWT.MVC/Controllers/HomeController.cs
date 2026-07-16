using CheritableApi_CleanArch_CQRS_JWT.Application.Queries;
using CheritableApi_CleanArch_CQRS_JWT.MVC.Models;
using MediatR;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace CheritableApi_CleanArch_CQRS_JWT.MVC.Controllers
{
    public class HomeController(IMediator mediator) : Controller
    {
        private readonly IMediator mediator = mediator;
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var query = new FinalReportQuery(userId);

            var result = await mediator.Send(query);

            return View(result);
        }

        public IActionResult Privacy()
        {
            return View();
        }

    }
}
