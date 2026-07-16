using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.ModelsSecurtiy;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands.AuthCommands
{
    public record LoginCommand(GetTokenLoginModel LoginModel) : IRequest<LoginResult>;

    public record LoginResult(IdentityResult IdentityResult, ApplicationUser? User = null);

    public class LoginHandler(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager) : IRequestHandler<LoginCommand, LoginResult>
    {
        private readonly UserManager<ApplicationUser> userManager = userManager;
        private readonly SignInManager<ApplicationUser> signInManager = signInManager;
        public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByNameAsync(request.LoginModel.UserName);
            if (user is not null)
            {
                // السطر ده هيولد SecurityStamp
                // جديد سليم ويحفظه في الداتا بيز
                await userManager.UpdateSecurityStampAsync(user);
            }

            if (user is null || !await userManager.CheckPasswordAsync(user, request.LoginModel.Password))
            {
                return new LoginResult(IdentityResult.Failed());
            }

            var rolesList = await userManager.GetRolesAsync(user);

            List<Claim> Claims = [];

            foreach (var role in rolesList)
                Claims.Add(new Claim("Roles", role));

            // Cookies
            await signInManager.SignInWithClaimsAsync(user, request.LoginModel.RememberMe, Claims);

            return new LoginResult(IdentityResult.Success, user);
        }
    }
}
