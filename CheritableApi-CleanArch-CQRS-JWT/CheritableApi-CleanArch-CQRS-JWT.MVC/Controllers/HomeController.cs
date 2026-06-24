using CheritableApi_CleanArch_CQRS_JWT.Application.Queries;
using CheritableApi_CleanArch_CQRS_JWT.MVC.Models;
using MediatR;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CheritableApi_CleanArch_CQRS_JWT.MVC.Controllers
{
    public class HomeController(IMediator mediator) : Controller
    {
        private readonly IMediator mediator = mediator;
        public async Task<IActionResult> Index()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var query = new FinalReportQuery();

            var result = await mediator.Send(query);

            return View(result);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
