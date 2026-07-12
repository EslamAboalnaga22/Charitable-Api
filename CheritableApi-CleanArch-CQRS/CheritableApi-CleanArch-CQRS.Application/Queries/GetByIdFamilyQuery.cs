using AutoMapper;
using CheritableApi_CleanArch_CQRS.Application.Behaviors.ResultPattern;
using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Core.Response;
using MediatR;
using Microsoft.Extensions.Caching.Hybrid;

namespace CheritableApi_CleanArch_CQRS.Application.Queries
{
    public record GetByIdFamilyQuery(int id) : IRequest<Result<FamilyDetails>>;

    public class GetByIdFamilyHandler(IAllService<Family> allService, IMapper mapper, HybridCache hybridCache) : IRequestHandler<GetByIdFamilyQuery, Result<FamilyDetails>>
    {
        private readonly IAllService<Family> allService = allService;
        private readonly IMapper mapper = mapper;
        private readonly HybridCache hybridCache = hybridCache;

        public async Task<Result<FamilyDetails>> Handle(GetByIdFamilyQuery request, CancellationToken cancellationToken)
        {
            var cacheKey = $"Family_{request.id}";

            var cachedFamily = await hybridCache.GetOrCreateAsync(cacheKey, async t =>
            {
                var family = await allService.GetById(request.id);

                if (family == null)
                    return Result<FamilyDetails>.Failure(new Error("Family not found", "Specified ID was not found."));

                var result = mapper.Map<FamilyDetails>(family);

                return Result<FamilyDetails>.Success(result);
            },
                tags: ["family"],
                cancellationToken: cancellationToken
                );


            return cachedFamily;
        }
    }
}
