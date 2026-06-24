using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetMemberMonthesQuery(int Id) : IRequest<IEnumerable<object>>;

    public class GetMemberMonthesHandler(IAllService<MonthlyRecord> allService, IMapper mapper) : IRequestHandler<GetMemberMonthesQuery, IEnumerable<object>>
    {
        private readonly IAllService<MonthlyRecord> allService = allService;
        private readonly IMapper mapper = mapper;
        public async Task<IEnumerable<object>> Handle(GetMemberMonthesQuery request, CancellationToken cancellationToken)
        {
            var monthlyRecords = await allService.GetAll();

            var result = mapper.Map<IEnumerable<MonthlyRecordDetails>>(monthlyRecords);

            var MonthsAsEnum = Enum.GetValues<Month>().Cast<Month>();

            var members = result.Where(x => x.MemberId == request.Id);
            var paidMonths = members.Select(x => x.Month);

            var MonthsAsClass = MonthsAsEnum.Select(m => new
            {
                Id = (int)m,
                Name = m.ToString()
            });

            var notPaidMonths = MonthsAsClass.Select(x => x.Name).Except(paidMonths);

            var notPaidMonthsAsEnum = notPaidMonths.Select(s => Enum.Parse<Month>(s));

            var resultObject = notPaidMonthsAsEnum.Select(m => new
            {
                Id = (int)m,
                Name = m.ToString()
            });

            return resultObject;
        }
    }

}
