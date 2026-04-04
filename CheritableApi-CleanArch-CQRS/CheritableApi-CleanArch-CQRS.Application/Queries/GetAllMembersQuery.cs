using AutoMapper;
using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS.Application.Queries
{
    public record GetAllMembersQuery() : IRequest<IEnumerable<MemberDetails>>;

    public class GetAllMemebersHandler(IAllService<Member> allService, IMapper mapper) : IRequestHandler<GetAllMembersQuery, IEnumerable<MemberDetails>>
    {
        private readonly IAllService<Member> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<IEnumerable<MemberDetails>> Handle(GetAllMembersQuery request, CancellationToken cancellationToken)
        {
            var members = await allService.GetAll();

            var result = mapper.Map<IEnumerable<MemberDetails>>(members);

            return result;
        }
    }
}
