using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands
{
    public record UpdateMonthlySupportCommand(int Id, MonthlySupportRequest MonthlySupportRequest) : IRequest<MonthlySupportDetails>;

    public class UpdateMonthlySupportHandler(IAllService<MonthlySupport> allService, IMapper mapper) : IRequestHandler<UpdateMonthlySupportCommand, MonthlySupportDetails>
    {
        private readonly IAllService<MonthlySupport> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<MonthlySupportDetails> Handle(UpdateMonthlySupportCommand request, CancellationToken cancellationToken)
        {
            var result = mapper.Map<MonthlySupport>(request.MonthlySupportRequest);
            result.Id = request.Id;

            var monthlyUpdate = allService.Update(result);

            var returnResult = mapper.Map<MonthlySupportDetails>(monthlyUpdate);

            return returnResult;
        }
    }

}
