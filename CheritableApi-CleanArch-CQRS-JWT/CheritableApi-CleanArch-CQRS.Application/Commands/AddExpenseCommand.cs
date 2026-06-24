using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands
{
    public record AddExpenseCommand(Expense Expense) : IRequest<Expense>;

    public class AddExpenseHandler(IAllService<Expense> allService, IMapper mapper) : IRequestHandler<AddExpenseCommand, Expense>
    {
        private readonly IAllService<Expense> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<Expense> Handle(AddExpenseCommand request, CancellationToken cancellationToken)
        {
            var result = mapper.Map<Expense>(request.Expense);

            var expense = await allService.Add(result);

            var returnResult = mapper.Map<Expense>(expense);

            return returnResult;
        }
    }

}
