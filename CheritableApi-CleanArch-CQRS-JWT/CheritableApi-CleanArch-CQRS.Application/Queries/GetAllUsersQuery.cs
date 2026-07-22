using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetAllUsersQuery() : IRequest<IEnumerable<UserDetails>>;

    public class GetAllUserssHandler(IAllService<ApplicationUser> allService, IAllService<Family> allServiceFamilies, IMapper mapper) : IRequestHandler<GetAllUsersQuery, IEnumerable<UserDetails>>
    {
        private readonly IAllService<ApplicationUser> allService = allService;
        private readonly IAllService<Family> allServiceFamilies = allServiceFamilies;
        private readonly IMapper mapper = mapper;

        public async Task<IEnumerable<UserDetails>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            var members = await allService.GetAll();
            var result = mapper.Map<IEnumerable<UserDetails>>(members);

            var families = await allServiceFamilies.GetAll();
            var resultFamily = mapper.Map<IEnumerable<FamilyDetails>>(families);

            return result;
        }
    }
}
