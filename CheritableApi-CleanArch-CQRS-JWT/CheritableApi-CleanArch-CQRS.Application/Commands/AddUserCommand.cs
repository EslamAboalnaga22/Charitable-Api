using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;


namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands
{
    public record AddUserCommand(CreateUserRequest MemberRequest, string ImagePath) : IRequest<RegisterResult>;

    public record RegisterResult(IdentityResult? IdentityResult = null, ApplicationUser? User = null, string? Message = null);

    public class AddUserHandler(IAllService<ApplicationUser> allService, IMapper mapper, UserManager<ApplicationUser> userManager) : IRequestHandler<AddUserCommand, RegisterResult>
    {
        private readonly IAllService<ApplicationUser> allService = allService;
        private readonly IMapper mapper = mapper;
        private readonly UserManager<ApplicationUser> userManager = userManager;

        public async Task<RegisterResult> Handle(AddUserCommand request, CancellationToken cancellationToken)
        {
            var x = await userManager.FindByNameAsync(request.MemberRequest.Name);

            if (x is not null)
                return new RegisterResult { Message = "Username is already registered!" };


            var coverName = await SaveCover(request.MemberRequest.Photo, request.ImagePath);


            var userModel = mapper.Map<ApplicationUser>(request.MemberRequest);
            userModel.Image = coverName;
            userModel.PasswordHash = request.MemberRequest.ConfirmPassword;

            var result = await userManager.CreateAsync(userModel); //request.MemberRequest.Password);

            if (!result.Succeeded)
            {
                var errors = string.Empty;
                foreach (var error in result.Errors)
                {
                    errors += $"{error.Description}";
                }

                return new RegisterResult { IdentityResult = result, Message = errors };
            }

            await userManager.AddToRoleAsync(userModel, "User");

            return new RegisterResult(result, userModel);
        }

        public async Task<string> SaveCover(IFormFile cover, string ImagePath)
        {
            var coverName = $"{Guid.NewGuid()}{Path.GetExtension(cover.FileName)}";

            var path = Path.Combine(ImagePath, coverName);

            using var stream = File.Create(path);
            await cover.CopyToAsync(stream);

            return coverName;
        }
    }
}
