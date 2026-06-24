using AutoMapper;
using CheritableApi_CleanArch_CQRS.Application.Behaviors.ResultPattern;
using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS.Application.Queries
{
    public record GetByIdFamilyQuery(int id) : IRequest<Result<FamilyDetails>>;

    public class GetByIdFamilyHandler(IAllService<Family> allService, IMapper mapper) : IRequestHandler<GetByIdFamilyQuery, Result<FamilyDetails>>
    {
        private readonly IAllService<Family> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<Result<FamilyDetails>> Handle(GetByIdFamilyQuery request, CancellationToken cancellationToken)
        {
            var family = await allService.GetById(request.id);

            if (family == null) 
                return Result<FamilyDetails>.Failure(new Error("Family not found", "Specified ID was not found."));

            var result = mapper.Map<FamilyDetails>(family);

            return Result<FamilyDetails>.Success(result);
        }
    }
}
