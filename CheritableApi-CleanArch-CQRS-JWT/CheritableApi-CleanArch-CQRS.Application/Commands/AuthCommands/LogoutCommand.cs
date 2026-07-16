using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands.AuthCommands
{
    public record LogoutCommand() : IRequest<bool>;

    public class LogoutHandler(SignInManager<ApplicationUser> signInManager) : IRequestHandler<LogoutCommand, bool>
    {
        private readonly SignInManager<ApplicationUser> signInManager = signInManager;
        public async Task<bool> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            await signInManager.SignOutAsync();
            return true;
        }
    }
}   


