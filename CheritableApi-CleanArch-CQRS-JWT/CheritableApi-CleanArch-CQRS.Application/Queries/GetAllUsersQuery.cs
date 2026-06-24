using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetAllUsersQuery() : IRequest<IEnumerable<UserDetails>>;

    public class GetAllUserssHandler(IAllService<ApplicationUser> allService, IMapper mapper) : IRequestHandler<GetAllUsersQuery, IEnumerable<UserDetails>>
    {
        private readonly IAllService<ApplicationUser> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<IEnumerable<UserDetails>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            var members = await allService.GetAll();

            var result = mapper.Map<IEnumerable<UserDetails>>(members);


            var familiesWithTotalAmount = result.GroupBy(x => x.FamilyName).Select(g => new
            {
                FamilyName = g.Key,
                Amount = g.Select(x => x.MonthlyRecords.Select(y => y.Amount))
                                                        .SelectMany(x => x).Sum()
            });

            

            //var familiesWithEveryMonth = result.GroupBy(x => x.MonthlyRecords.Select(x => x.Month)
            //.Select(g => new
            //{
            //    Month = g.Key,
            //    Amount = g.Select(x => x.Amount).Sum()
            //});


            return result;
        }
    }
}
