using AutoMapper;
using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Interfaces.Caching;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS.Application.Queries
{
    public record GetAllMembersQuery() : IRequest<IEnumerable<MemberDetails>>;

    public class GetAllMemebersHandler(IAllService<Member> allService, IMapper mapper, IInMemeoryService inMemoryService) : IRequestHandler<GetAllMembersQuery, IEnumerable<MemberDetails>>
    {
        private readonly IAllService<Member> allService = allService;
        private readonly IMapper mapper = mapper;
        private readonly IInMemeoryService inMemoryService = inMemoryService;

        public async Task<IEnumerable<MemberDetails>> Handle(GetAllMembersQuery request, CancellationToken cancellationToken)
        {
            var cacheMembers = inMemoryService.GetData<IEnumerable<MemberDetails>>("members");

            if (cacheMembers is not null && cacheMembers.Any())
                return cacheMembers;

            var members = await allService.GetAll();

            var result = mapper.Map<IEnumerable<MemberDetails>>(members);

            var expireDate = DateTimeOffset.UtcNow.AddMinutes(5);

            inMemoryService.SetData("members", result, expireDate);

            return result;
        }
    }
}
