using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetAllDonationQuery() : IRequest<IEnumerable<Donation>>;

    public class GetAllDonationHandler(IAllService<Donation> allService, IMapper mapper) : IRequestHandler<GetAllDonationQuery, IEnumerable<Donation>>
    {
        private readonly IAllService<Donation> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<IEnumerable<Donation>> Handle(GetAllDonationQuery request, CancellationToken cancellationToken)
        {
            var donations = await allService.GetAll();

            var result = mapper.Map<IEnumerable<Donation>>(donations);

            return result;
        }
    }
}
