using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;
using System.Text;
using System.Text.RegularExpressions;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetAllMonthlySupportQuery() : IRequest<IEnumerable<MonthlySupportDetails>>;

    public class GetAllMonthlySupportHandler(IAllService<MonthlySupport> allService, IMapper mapper) : IRequestHandler<GetAllMonthlySupportQuery, IEnumerable<MonthlySupportDetails>>
    {
        private readonly IAllService<MonthlySupport> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<IEnumerable<MonthlySupportDetails>> Handle(GetAllMonthlySupportQuery request, CancellationToken cancellationToken)
        {
            var monthlySupports = await allService.GetAll();

            var result = mapper.Map<IEnumerable<MonthlySupportDetails>>(monthlySupports);

            //var monthlyTotals = result.GroupBy(x => x.Month).Select(g => new
            //{
            //    Month = g.Key,
            //    Amount = g.Select(x => x.Amount).Sum()
            //});

            //var x = monthlyTotals.Select(x => new { x.Month, x.Amount });

            return result;
        }
    }
}
