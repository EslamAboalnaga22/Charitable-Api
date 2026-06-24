using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetByIdSupportQuery(int Id) : IRequest<SupportDetails>;

    public class GetByIdSupportHandler(IAllService<Support> allService, IMapper mapper) : IRequestHandler<GetByIdSupportQuery, SupportDetails>
    {
        private readonly IAllService<Support> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<SupportDetails> Handle(GetByIdSupportQuery request, CancellationToken cancellationToken)
        {
            var support = await allService.GetById(request.Id);

            var result = mapper.Map<SupportDetails>(support);

            return result;
        }
    }

}
