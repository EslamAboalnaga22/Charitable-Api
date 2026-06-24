using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetByIdFamilyQuery(int id) : IRequest<FamilyDetails>;

    public class GetByIdFamilyHandler(IAllService<Family> allService, IMapper mapper) : IRequestHandler<GetByIdFamilyQuery, FamilyDetails>
    {
        private readonly IAllService<Family> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<FamilyDetails> Handle(GetByIdFamilyQuery request, CancellationToken cancellationToken)
        {
            var family = await allService.GetById(request.id);

            var result = mapper.Map<FamilyDetails>(family);

            return result;
        }
    }
}
