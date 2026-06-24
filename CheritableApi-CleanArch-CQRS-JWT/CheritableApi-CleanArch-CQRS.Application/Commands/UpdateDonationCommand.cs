using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands
{
    public record UpdateDonationCommand(int Id, Donation Donation) : IRequest<Donation>;

    public class UpdateDonationHandler(IAllService<Donation> allService, IMapper mapper) : IRequestHandler<UpdateDonationCommand, Donation>
    {
        private readonly IAllService<Donation> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<Donation> Handle(UpdateDonationCommand request, CancellationToken cancellationToken)
        {
            var result = mapper.Map<Donation>(request.Donation);
            result.Id = request.Id;

            var donation = allService.Update(result);

            var returnResult = mapper.Map<Donation>(donation);

            return returnResult;
        }
    }

}
