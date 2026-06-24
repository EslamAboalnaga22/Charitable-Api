using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record FilterNamesInPageQuery(string Name) : IRequest<IEnumerable<MonthlyRecordDetails>>;

    public class FilterNamesInPageHandler(IAllService<MonthlyRecord> allService, IMapper mapper) : IRequestHandler<FilterNamesInPageQuery, IEnumerable<MonthlyRecordDetails>>
    {
        private readonly IAllService<MonthlyRecord> allService = allService;
        private readonly IMapper mapper = mapper;
        public async Task<IEnumerable<MonthlyRecordDetails>> Handle(FilterNamesInPageQuery request, CancellationToken cancellationToken)
        {
            var monthlyRecords = await allService.GetAll();

            var result = mapper.Map<IEnumerable<MonthlyRecordDetails>>(monthlyRecords);

            var names = result.Where(x => x.Member.Equals(request.Name, StringComparison.CurrentCultureIgnoreCase));

            return names;
        }
    }
}

