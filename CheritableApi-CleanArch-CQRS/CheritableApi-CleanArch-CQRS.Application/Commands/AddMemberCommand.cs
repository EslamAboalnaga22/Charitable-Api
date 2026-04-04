using AutoMapper;
using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Core.Request;
using CheritableApi_CleanArch_CQRS.Core.Response;
using MediatR;
using Microsoft.AspNetCore.Http;


namespace CheritableApi_CleanArch_CQRS.Application.Commands
{
    public record AddMemberCommand(CreateMemberRequest MemberRequest, string ImagePath) : IRequest<MemberDetails>;
    
    public class AddMemberHandler(IAllService<Member> allService, IMapper mapper) : IRequestHandler<AddMemberCommand, MemberDetails>
    {
        private readonly IAllService<Member> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<MemberDetails> Handle(AddMemberCommand request, CancellationToken cancellationToken)
        {
            var coverName = await SaveCover(request.MemberRequest.Photo, request.ImagePath);

            var result = mapper.Map<Member>(request.MemberRequest);
            result.Image = coverName;

            var member = await allService.Add(result);

            var returnResult = mapper.Map<MemberDetails>(member);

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
