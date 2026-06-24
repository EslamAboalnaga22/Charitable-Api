using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWTApplication.Commands
{
    public record AddDonationCommand(Donation Donation) : IRequest<Donation>;

    public class AddDonationHandler(IAllService<Donation> allService, IMapper mapper) : IRequestHandler<AddDonationCommand, Donation>
    {
        private readonly IAllService<Donation> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<Donation> Handle(AddDonationCommand request, CancellationToken cancellationToken)
        {
            var result = mapper.Map<Donation>(request.Donation);

            var donation = await allService.Add(result);

            var returnResult = mapper.Map<Donation>(donation);

            return returnResult;
        }
    }
}
