using AutoMapper;
using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Core.Request;
using CheritableApi_CleanArch_CQRS.Core.Response;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS.Application.Commands
{
    public record UpdateMemberCommand(int id, CreateMemberRequest MemberRequest, string ImagePath) : IRequest<MemberDetails>;

    public class UpdateMemberHandler(IAllService<Member> allService, IMapper mapper) : IRequestHandler<UpdateMemberCommand, MemberDetails>
    {
        private readonly IAllService<Member> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<MemberDetails> Handle(UpdateMemberCommand request, CancellationToken cancellationToken)
        {
            var mbr = await allService.GetById(request.id);

            var result = mapper.Map<Member>(request.MemberRequest);
            result.Id = request.id;

            var hasNewCover = request.MemberRequest.Photo != null;
            var oldCover = mbr.Image;

            if (hasNewCover)
                result.Image = await SaveCover(request.MemberRequest.Photo, request.ImagePath);

            var memberUpdate = allService.Update(result);
            
            if(hasNewCover)
            {
                var cov = Path.Combine(request.ImagePath, oldCover);
                File.Delete(cov);
            }

            var returnResult = mapper.Map<MemberDetails>(memberUpdate);

            return returnResult;
        }

        public async Task<string> SaveCover(IFormFile cover, string ImagePath)
        {
            var coverName = $"{Guid.NewGuid()}{Path.GetExtension(cover.Name)}";

            var path = Path.Combine(ImagePath, coverName);

            using var stream = File.Create(path);
            await cover.CopyToAsync(stream);

            return coverName;
        }
    }
}
