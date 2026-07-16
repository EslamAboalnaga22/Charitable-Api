using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.ModelsSecurtiy;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands.AuthCommands
{
    public record ChangePasswordCommand(ChangePasswordModel ChangePasswordModelLoginModel) : IRequest<bool>;

    public class ChangePasswordHandler(UserManager<ApplicationUser> userManager) : IRequestHandler<ChangePasswordCommand, bool>
    {
        private readonly UserManager<ApplicationUser> userManager = userManager;
        public async Task<bool> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByNameAsync(request.ChangePasswordModelLoginModel.UserName);

            if (user is null)
                return false;


            var isMatch = await userManager.CheckPasswordAsync(user, request.ChangePasswordModelLoginModel.OldPassword);

            if (!isMatch)
                return false;


            var result = await userManager.ChangePasswordAsync(user, request.ChangePasswordModelLoginModel.OldPassword, request.ChangePasswordModelLoginModel.NewPassword);

            return result.Succeeded;
        }
    }
}
           
