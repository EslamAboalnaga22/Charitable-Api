using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands
{
    public record DeleteMonthlySupportCommand(int Id) : IRequest<MonthlySupportDetails>;

    public class DeleteMonthlySupportHandler(IAllService<MonthlySupport> allService, IMapper mapper) : IRequestHandler<DeleteMonthlySupportCommand, MonthlySupportDetails>
    {
        private readonly IAllService<MonthlySupport> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<MonthlySupportDetails> Handle(DeleteMonthlySupportCommand request, CancellationToken cancellationToken)
        {
            var monthly = await allService.GetById(request.Id);

            allService.Delete(monthly);

            var returnResult = mapper.Map<MonthlySupportDetails>(monthly);

            return returnResult;
        }
    }

}
