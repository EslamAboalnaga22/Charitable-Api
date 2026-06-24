using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetAllExpenseQuery() : IRequest<IEnumerable<Expense>>;

    public class GetAllExpenseHandler(IAllService<Expense> allService, IMapper mapper) : IRequestHandler<GetAllExpenseQuery, IEnumerable<Expense>>
    {
        private readonly IAllService<Expense> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<IEnumerable<Expense>> Handle(GetAllExpenseQuery request, CancellationToken cancellationToken)
        {
            var expenses = await allService.GetAll();

            var result = mapper.Map<IEnumerable<Expense>>(expenses);

            return result;
        }
    }

}
