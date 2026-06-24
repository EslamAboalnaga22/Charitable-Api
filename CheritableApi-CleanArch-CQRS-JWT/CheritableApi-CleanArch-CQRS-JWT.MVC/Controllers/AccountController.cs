using CheritableApi_CleanArch_CQRS_JWT.Application.Commands;
using CheritableApi_CleanArch_CQRS_JWT.Application.Commands.AuthCommands;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.ModelsSecurtiy;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CheritableApi_CleanArch_CQRS_JWT.MVC.Controllers
{
    public class AccountController(IMediator mediator) : Controller
    {
        private readonly IMediator mediator = mediator;

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(GetTokenLoginModel request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var command = new LoginCommand(request);

            var result = await mediator.Send(command);

            if (!result.IdentityResult.Succeeded)
            {
                return View();
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AssignRole()
        {
            return View();
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> AssignRole(GetTokenLoginModel request)
        //{

        //}
    }
}
