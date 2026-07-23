using CheritableApi_CleanArch_CQRS_JWT.Application.Commands;
using CheritableApi_CleanArch_CQRS_JWT.Application.Queries;
using CheritableApi_CleanArch_CQRS_JWT.Application.Queries.AuthQuery;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CheritableApi_CleanArch_CQRS_JWT.MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController(IMediator mediator, IWebHostEnvironment environment) : Controller
    {
        private readonly IMediator mediator = mediator;
        private readonly IWebHostEnvironment environment = environment;
        private readonly string ImagePath = $"{environment.WebRootPath}/images/members";

        [HttpGet("user/{pageNumber:int}/{familyId:int?}")]
        public async Task<IActionResult> Index(int pageNumber = 1, int familyId = 0)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // for drop down list
            var queryFamilies = new GetAllFamilyQuery();
            var resultFamilies = await mediator.Send(queryFamilies);

            var query = new GetAllUsersQuery(pageNumber, familyId);
            var result = await mediator.Send(query);


            var firstUser = result.FirstOrDefault();

            firstUser?.Families = resultFamilies;

            return View(result);



            //IEnumerable<UserDetails> result = [];

            //if (familyId.HasValue)
            //{
            //    var queryFilter = new FilterUsersByFamilyIdQuery(familyId.Value);
            //    result = await mediator.Send(queryFilter);
            //}

            //if (!result.Any())
            //{
            //    var query = new GetAllUsersQuery(pageNumber);
            //    result = await mediator.Send(query);

            //}


            //return View(result);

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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var command = new AddUserCommand(request, ImagePath);

            var result = await mediator.Send(command);

            if (!result.IdentityResult.Succeeded)
                return BadRequest(result.Message);

            return RedirectToAction(nameof(Index), "user" ,new { pageNumber = 1 });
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

            return RedirectToAction(nameof(Index), "user", new { pageNumber = 1 });
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new DeleteUserCommand(id);

            var result = await mediator.Send(command);

            if (result == null)
                return BadRequest();

            return RedirectToAction(nameof(Index), "user", new { pageNumber = 1 });
        }
    }
}
