using CheritableApi_CleanArch_CQRS_JWT.Application.Commands.AuthCommands;
using CheritableApi_CleanArch_CQRS_JWT.Core.ModelsSecurtiy;
using MediatR;
using Microsoft.AspNetCore.Authorization;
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
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var command = new ChangePasswordCommand(request);

            var result = await mediator.Send(command);

            if (!result)
            {
                return View();
            }

            return RedirectToAction("SignOut");
        }

        [HttpGet]
        public IActionResult AssignRole()
        {
            return View();
        }


        public async Task<IActionResult> SignOut()
        {
            var command = new LogoutCommand();

            var result = await mediator.Send(command);

            if (!result )
            {
                return View();
            }

            //return RedirectToAction("Index", "Home");
            return RedirectToAction("Login");       
        }
    }
}
