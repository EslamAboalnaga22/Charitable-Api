using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record FinalMonthlyReportQuery() : IRequest<IEnumerable<UserDetails>>;

    public class FinalMonthlyReportHandler(IAllService<ApplicationUser> allService, IMapper mapper) :
        IRequestHandler<FinalMonthlyReportQuery, IEnumerable<UserDetails>>
    {
        private readonly IAllService<ApplicationUser> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<IEnumerable<UserDetails>> Handle(FinalMonthlyReportQuery request, CancellationToken cancellationToken)
        {
            var members = await allService.GetAll();

            var result = mapper.Map<IEnumerable<UserDetails>>(members);

            var families = result.GroupBy(x => x.FamilyName).Select(g => new
            {
                //FamilyId = g.Key,
                //FamilyName = g.First().FamilyName,
                //Members = g.ToList()
                FamilyName = g.Key,
                Members = g.ToList()
            });

            return result;

        }
    }
}
