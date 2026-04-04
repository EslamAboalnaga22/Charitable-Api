using AutoMapper;
using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Core.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS.Application.Queries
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

            return result;
        }
    }
}
