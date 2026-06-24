using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands
{
    public record UpdateExpenseCommand(int Id, Expense Expense) : IRequest<Expense>;

    public class UpdateExpenseHandler(IAllService<Expense> allService, IMapper mapper) : IRequestHandler<UpdateExpenseCommand, Expense>
    {
        private readonly IAllService<Expense> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<Expense> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
        {
            var result = mapper.Map<Expense>(request.Expense);
            result.Id = request.Id;

            var expense = allService.Update(result);

            var returnResult = mapper.Map<Expense>(expense);

            return returnResult;
        }
    }
}
