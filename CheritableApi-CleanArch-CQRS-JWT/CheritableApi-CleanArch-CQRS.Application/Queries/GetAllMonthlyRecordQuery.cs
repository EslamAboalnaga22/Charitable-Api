using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetAllMonthlyRecordQuery() : IRequest<IEnumerable<MonthlyRecordDetails>>;

    public class GetAllMonthlyRecordHandler(IAllService<MonthlyRecord> allService, IMapper mapper) : IRequestHandler<GetAllMonthlyRecordQuery, IEnumerable<MonthlyRecordDetails>>
    {
        private readonly IAllService<MonthlyRecord> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<IEnumerable<MonthlyRecordDetails>> Handle(GetAllMonthlyRecordQuery request, CancellationToken cancellationToken)
        {
            var monthlyRecords = await allService.GetAll();

            var result = mapper.Map<IEnumerable<MonthlyRecordDetails>>(monthlyRecords);

            //var monthlyTotals = result.GroupBy(x => x.Month).Select(g => new
            //{
            //    Month = g.Key,
            //    Amount = g.Select(x => x.Amount).Sum()
            //});

            //var x = monthlyTotals.ToList();

            return result;
        }
    }
}
