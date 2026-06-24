using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetByIdExpenseQuery(int Id) : IRequest<Expense>;

    public class GetByIdExpenseHandler(IAllService<Expense> allService, IMapper mapper) : IRequestHandler<GetByIdExpenseQuery, Expense>
    {
        private readonly IAllService<Expense> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<Expense> Handle(GetByIdExpenseQuery request, CancellationToken cancellationToken)
        {
            var expense = await allService.GetById(request.Id);

            var result = mapper.Map<Expense>(expense);

            return result;
        }
    }
}
