using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetAllFamilyQuery() : IRequest<IEnumerable<FamilyDetails>>;

    public class GetAllFamilyHandler(IAllService<Family> allService, IMapper mapper) : IRequestHandler<GetAllFamilyQuery, IEnumerable<FamilyDetails>>
    {
        private readonly IAllService<Family> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<IEnumerable<FamilyDetails>> Handle(GetAllFamilyQuery request, CancellationToken cancellationToken)
        {
            var families = await allService.GetAll();

            if (families is null)
                throw new ArgumentNullException();

            var result = mapper.Map<IEnumerable<FamilyDetails>>(families);
            return result;
        }
    }
}
