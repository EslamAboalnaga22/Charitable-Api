using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands
{
    public record AddMonthlyRecordCommand(MonthlyRecordRequest MonthlyRecordRequest) : IRequest<MonthlyRecordDetails>;

    public class AddMonthlyRecordHandler(IAllService<MonthlyRecord> allService, IMapper mapper) : IRequestHandler<AddMonthlyRecordCommand, MonthlyRecordDetails>
    {
        private readonly IAllService<MonthlyRecord> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<MonthlyRecordDetails> Handle(AddMonthlyRecordCommand request, CancellationToken cancellationToken)
        {
            var result = mapper.Map<MonthlyRecord>(request.MonthlyRecordRequest);

            var monthlyRecord = await allService.Add(result);

            var returnResult = mapper.Map<MonthlyRecordDetails>(monthlyRecord);

            return returnResult;
        }
    }
}
