using AutoMapper;
using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Core.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS.Application.Commands
{
    public record DeleteMonthlyRecordCommand(int id) : IRequest<MonthlyRecordDetails>;

    public class DeleteMonthlyRecordHandler(IAllService<MonthlyRecord> allService, IMapper mapper) : IRequestHandler<DeleteMonthlyRecordCommand, MonthlyRecordDetails>
    {
        private readonly IAllService<MonthlyRecord> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<MonthlyRecordDetails> Handle(DeleteMonthlyRecordCommand request, CancellationToken cancellationToken)
        {
            var monthly = await allService.GetById(request.id);

            allService.Delete(monthly);

            var returnResult = mapper.Map<MonthlyRecordDetails>(monthly);

            return returnResult;
        }
    }
}
