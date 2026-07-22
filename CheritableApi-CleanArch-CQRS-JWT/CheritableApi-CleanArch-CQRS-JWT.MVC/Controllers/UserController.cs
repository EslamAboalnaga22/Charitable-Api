using CheritableApi_CleanArch_CQRS_JWT.Application.Commands;
using CheritableApi_CleanArch_CQRS_JWT.Application.Queries;
using CheritableApi_CleanArch_CQRS_JWT.Application.Queries.AuthQuery;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CheritableApi_CleanArch_CQRS_JWT.MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController(IMediator mediator, IWebHostEnvironment environment) : Controller
    {
        private readonly IMediator mediator = mediator;
        private readonly IWebHostEnvironment environment = environment;
        private readonly string ImagePath = $"{environment.WebRootPath}/images/members";
        public async Task<IActionResult> Index()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var query = new GetAllUsersQuery();
            var result = await mediator.Send(query);

            var queryFamilies = new GetAllFamilyQuery();
            var resultFamilies = await mediator.Send(queryFamilies);

            if(result is not null)
            {
                for (int i = 0; i < 1; i++)
                {
                    result.ElementAt(i).Families = resultFamilies;
                }
            }       

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var query = new GetAllFamilyQuery();

            var result = await mediator.Send(query);

            CreateUserRequest viewModel = new()
            {
                Families = result
            };

            return View(viewModel);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetUsersAfterFamilyFilter(int id)
        {
            var query = new FilterUsersByFamilyIdQuery(id);
            var result = await mediator.Send(query);

            return Json(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var command = new AddUserCommand(request,ImagePath);

            var result = await mediator.Send(command);

            if (!result.IdentityResult.Succeeded)
                return BadRequest(result.Message);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {

            var queryUser = new GetByIdUserQuery(id);
            var resultUser = await mediator.Send(queryUser);

            var queryFamilies = new GetAllFamilyQuery();
            var resultFamilies = await mediator.Send(queryFamilies);

            var queryUserRoles = new GetUserRolesQuery(id.ToString());
            var resultUserRoles = await mediator.Send(queryUserRoles);

            UpdateUserRequest viewModel = new()
            {
                Name = resultUser.MemberName,
                FamilyId = resultUser.FamilyId,
                Families = resultFamilies,
                CurrentPhoto = resultUser.Image,
                IsAdmin = resultUserRoles.Contains("Admin"),
                IsUser = resultUserRoles.Contains("User")
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateUserRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new UpdateUserCommand(id, request, ImagePath);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new DeleteUserCommand(id);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }
    }
}
