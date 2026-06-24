using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JW.Application.Commands
{
    public record AddMonthlySupportCommand(MonthlySupportRequest MonthlySupportRequest) : IRequest<MonthlySupportDetails>;

    public class AddMonthlySupportHandler(IAllService<MonthlySupport> allService, IMapper mapper) : IRequestHandler<AddMonthlySupportCommand, MonthlySupportDetails>
    {
        private readonly IAllService<MonthlySupport> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<MonthlySupportDetails> Handle(AddMonthlySupportCommand request, CancellationToken cancellationToken)
        {
            var result = mapper.Map<MonthlySupport>(request.MonthlySupportRequest);

            var monthlySupport = await allService.Add(result);

            var returnResult = mapper.Map<MonthlySupportDetails>(monthlySupport);

            return returnResult;
        }
    }
}
