using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetAllSupportQuery() : IRequest<IEnumerable<SupportDetails>>;

    public class GetAllSupportHandler(IAllService<Support> allService, IMapper mapper) : IRequestHandler<GetAllSupportQuery, IEnumerable<SupportDetails>>
    {
        private readonly IAllService<Support> allService = allService;
        private readonly IMapper mapper = mapper;
        public async Task<IEnumerable<SupportDetails>> Handle(GetAllSupportQuery request, CancellationToken cancellationToken)
        {
            var supports = await allService.GetAll();

            var result = mapper.Map<IEnumerable<SupportDetails>>(supports);

            return result;
        }
    }
}
