using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWTT.Application.Commands
{
    public record DeleteDonationCommand(int Id) : IRequest<Donation>;

    public class DeleteDonationHandler(IAllService<Donation> allService, IMapper mapper) : IRequestHandler<DeleteDonationCommand, Donation>
    {
        private readonly IAllService<Donation> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<Donation> Handle(DeleteDonationCommand request, CancellationToken cancellationToken)
        {
            var donation = await allService.GetById(request.Id);

            allService.Delete(donation);

            var returnResult = mapper.Map<Donation>(donation);

            return returnResult;
        }
    }
}
