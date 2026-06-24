using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record FilterNamesWithLettersQuery(string Letters) : IRequest<IEnumerable<string>>;

    public class FilterNamesWithLettersHandler(IAllService<MonthlyRecord> allService, IMapper mapper) : IRequestHandler<FilterNamesWithLettersQuery, IEnumerable<string>>
    {
        private readonly IAllService<MonthlyRecord> allService = allService;
        private readonly IMapper mapper = mapper;
        public async Task<IEnumerable<string>> Handle(FilterNamesWithLettersQuery request, CancellationToken cancellationToken)
        {
            var monthlyRecords = await allService.GetAll();

            var result = mapper.Map<IEnumerable<MonthlyRecordDetails>>(monthlyRecords);

            var names = result
                .Select(x =>x.Member)
                .Where(x => x.Contains(request.Letters,StringComparison.CurrentCultureIgnoreCase))
                .Distinct();

            return names;
        }
    }
}
