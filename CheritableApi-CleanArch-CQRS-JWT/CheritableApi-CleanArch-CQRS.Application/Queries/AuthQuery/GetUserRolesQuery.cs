using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries.AuthQuery
{
    public record GetUserRolesQuery(string Id) : IRequest<IEnumerable<string>>;

    public class GetUserRolesHandler(UserManager<ApplicationUser> userManager) : IRequestHandler<GetUserRolesQuery, IEnumerable<string>>
    {
        private readonly UserManager<ApplicationUser> userManager = userManager;
        public async Task<IEnumerable<string>> Handle(GetUserRolesQuery request, CancellationToken cancellationToken)
        {
            var user = await userManager.FindByIdAsync(request.Id.ToString()) ?? throw new Exception("User not found");

            var userRoles = await userManager.GetRolesAsync(user);

            return userRoles;
        }
    }
}
