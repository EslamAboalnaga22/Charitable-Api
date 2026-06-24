using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetByIdDonationQuery(int Id) : IRequest<Donation>;

    public class GetByIdDonationHandler(IAllService<Donation> allService, IMapper mapper) : IRequestHandler<GetByIdDonationQuery, Donation>
    {
        private readonly IAllService<Donation> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<Donation> Handle(GetByIdDonationQuery request, CancellationToken cancellationToken)
        {
            var donation = await allService.GetById(request.Id);

            var result = mapper.Map<Donation>(donation);

            return result;
        }
    }
}
