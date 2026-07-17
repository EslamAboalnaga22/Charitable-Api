using AutoMapper;
using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Interfaces.Caching;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Core.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS.Application.Queries
{
    public record GetAllMonthlyRecordQuery() : IRequest<IEnumerable<MonthlyRecordDetails>>;

    public class GetAllMonthlyRecordHandler(IAllService<MonthlyRecord> allService, IMapper mapper, IRedisCacheService redisCache) : IRequestHandler<GetAllMonthlyRecordQuery, IEnumerable<MonthlyRecordDetails>>
    {
        private readonly IAllService<MonthlyRecord> allService = allService;
        private readonly IMapper mapper = mapper;
        private readonly IRedisCacheService redisCache = redisCache;
        private static DateTime _recoveryTime = DateTime.UtcNow;

        public async Task<IEnumerable<MonthlyRecordDetails>> Handle(GetAllMonthlyRecordQuery request, CancellationToken cancellationToken)
        {
           // var cacheRecords = redisCache.GetData<IEnumerable<MonthlyRecordDetails>>("monthlyRecords");

           // if (cacheRecords != null)
                //return cacheRecords;

            if(_recoveryTime > DateTime.UtcNow)
                throw new Exception("Service Not Available");

            if(_recoveryTime< DateTime.UtcNow && Random.Shared.Next(1,4) == 1)
            {
                _recoveryTime = DateTime.UtcNow.AddSeconds(25);
            }

            var monthlyRecords = await allService.GetAll();

            var result = mapper.Map<IEnumerable<MonthlyRecordDetails>>(monthlyRecords);

            //redisCache.SetData("monthlyRecords", result);

            return result;
        }
    }
}
