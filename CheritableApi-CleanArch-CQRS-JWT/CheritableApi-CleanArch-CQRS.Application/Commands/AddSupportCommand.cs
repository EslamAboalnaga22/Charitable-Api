using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands
{
    public record AddSupportCommand(SupportRequest SupportRequest) : IRequest<SupportDetails>;

    public class AddSupportHandler(IAllService<Support> allService, IMapper mapper) : IRequestHandler<AddSupportCommand, SupportDetails>
    {
        private readonly IAllService<Support> allService = allService;
        private readonly IMapper mapper = mapper;
        public async Task<SupportDetails> Handle(AddSupportCommand request, CancellationToken cancellationToken)
        {
            var result = mapper.Map<Support>(request.SupportRequest);

            var support = await allService.Add(result);

            var returnResult = mapper.Map<SupportDetails>(support);

            return returnResult;
        }
    }
}
