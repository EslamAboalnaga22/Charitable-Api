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
    public record UpdateUserCommand(int Id, UpdateUserRequest MemberRequest, string ImagePath) : IRequest<UserDetails>;

    public class UpdateUserHandler(IAllService<ApplicationUser> allService, IMapper mapper, UserManager<ApplicationUser> userManager) : IRequestHandler<UpdateUserCommand, UserDetails>
    {
        private readonly IAllService<ApplicationUser> allService = allService;
        private readonly IMapper mapper = mapper;
        private readonly UserManager<ApplicationUser> userManager = userManager;

        public async Task<UserDetails> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            //var mbr = await allService.GetById(request.Id);
            var user = await userManager.FindByIdAsync(request.Id.ToString()) ?? throw new Exception("User not found");

            var hasNewCover = request.MemberRequest.Photo != null;
            var oldCover = user.Image;

            if (hasNewCover)
                user.Image = await SaveCover(request.MemberRequest.Photo, request.ImagePath);
            
            if(hasNewCover)
            {
                var cov = Path.Combine(request.ImagePath, oldCover);
                File.Delete(cov);
            }


            // Roles
            var hasAdminRole = await userManager.IsInRoleAsync(user, "Admin");
            if (!hasAdminRole && request.MemberRequest.IsAdmin)
            {
                await userManager.AddToRoleAsync(user, "Admin");
            }
            else if(hasAdminRole && !request.MemberRequest.IsAdmin)
            {
                await userManager.RemoveFromRoleAsync(user, "Admin");
            }

            var hasUserRole = await userManager.IsInRoleAsync(user, "User");
            if (!hasUserRole && request.MemberRequest.IsUser)
            {
                await userManager.AddToRoleAsync(user, "User");
            }
            else if (hasUserRole && !request.MemberRequest.IsUser)
            {
                await userManager.RemoveFromRoleAsync(user, "User");
            }

            await userManager.UpdateAsync(user);

            var returnResult = mapper.Map<UserDetails>(user);

            return returnResult;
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
