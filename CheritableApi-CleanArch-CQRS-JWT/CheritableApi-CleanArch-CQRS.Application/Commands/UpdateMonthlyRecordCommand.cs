using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands
{
    public record UpdateMonthlyRecordCommand(int id, MonthlyRecordRequest MonthlyRecordRequest) : IRequest<MonthlyRecordDetails>;

    public class UpdateMonthlyRecordHandler(IAllService<MonthlyRecord> allService, IMapper mapper) : IRequestHandler<UpdateMonthlyRecordCommand, MonthlyRecordDetails>
    {
        private readonly IAllService<MonthlyRecord> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<MonthlyRecordDetails> Handle(UpdateMonthlyRecordCommand request, CancellationToken cancellationToken)
        {
            var result = mapper.Map<MonthlyRecord>(request.MonthlyRecordRequest);
            result.Id = request.id;

            var monthlyUpdate = allService.Update(result);

            var returnResult = mapper.Map<MonthlyRecordDetails>(monthlyUpdate);

            return returnResult;
        }
    }
}
