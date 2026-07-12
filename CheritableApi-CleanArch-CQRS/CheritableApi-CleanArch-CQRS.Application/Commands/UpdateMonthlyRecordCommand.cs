using AutoMapper;
using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Core.Request;
using CheritableApi_CleanArch_CQRS.Core.Response;
using MediatR;
using Microsoft.AspNetCore.OutputCaching;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS.Application.Commands
{
    public record UpdateMonthlyRecordCommand(int id, MonthlyRecordRequest MonthlyRecordRequest) : IRequest<MonthlyRecordDetails>;

    public class UpdateMonthlyRecordHandler(IAllService<MonthlyRecord> allService, IMapper mapper, IOutputCacheStore outputCache) : IRequestHandler<UpdateMonthlyRecordCommand, MonthlyRecordDetails>
    {
        private readonly IAllService<MonthlyRecord> allService = allService;
        private readonly IMapper mapper = mapper;
        private readonly IOutputCacheStore outputCache = outputCache;

        public async Task<MonthlyRecordDetails> Handle(UpdateMonthlyRecordCommand request, CancellationToken cancellationToken)
        {
            var result = mapper.Map<MonthlyRecord>(request.MonthlyRecordRequest);
            result.Id = request.id;

            var monthlyUpdate = allService.Update(result);

            var returnResult = mapper.Map<MonthlyRecordDetails>(monthlyUpdate);

            await outputCache.EvictByTagAsync("monthly-record-id", cancellationToken);

            return returnResult;
        }
    }
}
