using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetByIdMonthlySupportQuery(int Id) : IRequest<MonthlySupportDetails>;

    public class GetByIdMonthlySupportHandler(IAllService<MonthlySupport> allService, IMapper mapper) : IRequestHandler<GetByIdMonthlySupportQuery, MonthlySupportDetails>
    {
        private readonly IAllService<MonthlySupport> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<MonthlySupportDetails> Handle(GetByIdMonthlySupportQuery request, CancellationToken cancellationToken)
        {
            var monthlySupport = await allService.GetById(request.Id);

            var result = mapper.Map<MonthlySupportDetails>(monthlySupport);

            return result;
        }
    }

}
