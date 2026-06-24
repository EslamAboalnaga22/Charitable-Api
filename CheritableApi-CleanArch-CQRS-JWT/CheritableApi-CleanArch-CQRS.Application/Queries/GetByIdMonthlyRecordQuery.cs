using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetByIdMonthlyRecordQuery(int id) : IRequest<MonthlyRecordDetails>;

    public class GetByIdMonthlyRecordHandler(IAllService<MonthlyRecord> allService, IMapper mapper) : IRequestHandler<GetByIdMonthlyRecordQuery, MonthlyRecordDetails>
    {
        private readonly IAllService<MonthlyRecord> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<MonthlyRecordDetails> Handle(GetByIdMonthlyRecordQuery request, CancellationToken cancellationToken)
        {
            var monthlyRecord = await allService.GetById(request.id);

            var result = mapper.Map<MonthlyRecordDetails>(monthlyRecord);

            return result;
        }
    }
}