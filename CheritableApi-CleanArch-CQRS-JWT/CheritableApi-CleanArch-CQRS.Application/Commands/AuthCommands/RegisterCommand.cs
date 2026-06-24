using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.ModelsSecurtiy;
using MediatR;
using Microsoft.AspNetCore.Identity;


namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands.AuthCommands
{
    public record RegisterCommand(RegisterModel RegisterModel) : IRequest<RegisterResult>;
    public record RegisterResult(IdentityResult? IdentityResult = null, ApplicationUser? User = null, string? Message = null);

    public class RegisterHandler(UserManager<ApplicationUser> userManager , SignInManager<ApplicationUser> signInManager) : IRequestHandler<RegisterCommand, RegisterResult>
    {
        private readonly UserManager<ApplicationUser> userManager = userManager;
        private readonly SignInManager<ApplicationUser> signInManager = signInManager;
        public async Task<RegisterResult> Handle(RegisterCommand request, CancellationToken  cancellationToken)
        {
            if (await userManager.FindByEmailAsync(request.RegisterModel.Email) is not null)
                return new RegisterResult { Message = "Email is already registered!" };

            if (await userManager.FindByNameAsync(request.RegisterModel.UserName) is not null)
                return new RegisterResult { Message = "Username is already registered!" };

            ApplicationUser userModel = new()
            {
                UserName = request.RegisterModel.UserName,
                Email = request.RegisterModel.Email,
            };

            var result = await userManager.CreateAsync(userModel, request.RegisterModel.Password);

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
    }
}
