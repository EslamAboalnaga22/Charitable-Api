using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{

    public record FilterUsersByFamilyIdQuery(int FamilyId = 0) : IRequest<IEnumerable<UserDetails>>;

    public class FilterUsersByFamilyIdHandler(IAllService<ApplicationUser> allService, IMapper mapper) : IRequestHandler<FilterUsersByFamilyIdQuery, IEnumerable<UserDetails>>
    {
        private readonly IAllService<ApplicationUser> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<IEnumerable<UserDetails>> Handle(FilterUsersByFamilyIdQuery  request, CancellationToken cancellationToken)
        {
            var members = await allService.GetAll();

            var membersIds = members.Select(x => x.FamilyId).Distinct().ToList();

            if (!membersIds.Contains(request.FamilyId))
            {
                return [];
            }

            var UsersWithFamilyId = members.Where(x=> x.Family.Id == request.FamilyId);

            var result = mapper.Map<IEnumerable<UserDetails>>(UsersWithFamilyId);


            return result;
        }
    }
}


