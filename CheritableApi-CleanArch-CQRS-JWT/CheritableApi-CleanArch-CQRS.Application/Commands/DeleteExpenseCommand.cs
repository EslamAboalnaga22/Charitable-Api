using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands
{
    public record DeleteExpenseCommand(int Id) : IRequest<Expense>;

    public class DeleteExpenseHandler(IAllService<Expense> allService, IMapper mapper) : IRequestHandler<DeleteExpenseCommand, Expense>
    {
        private readonly IAllService<Expense> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<Expense> Handle(DeleteExpenseCommand request, CancellationToken cancellationToken)
        {
            var expense = await allService.GetById(request.Id);

            allService.Delete(expense);

            var returnResult = mapper.Map<Expense>(expense);

            return returnResult;
        }
    }
}
