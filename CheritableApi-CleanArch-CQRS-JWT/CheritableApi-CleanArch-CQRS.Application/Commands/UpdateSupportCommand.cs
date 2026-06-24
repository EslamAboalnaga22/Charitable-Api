using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands
{
    public record UpdateSupportCommand(int Id, SupportRequest SupportRequest) : IRequest<SupportDetails>;

    public class UpdateSupportHandler(IAllService<Support> allService, IMapper mapper) : IRequestHandler<UpdateSupportCommand, SupportDetails>
    {
        private readonly IAllService<Support> allService = allService;
        private readonly IMapper mapper = mapper;
        public async Task<SupportDetails> Handle(UpdateSupportCommand request, CancellationToken cancellationToken)
        {
            var result = mapper.Map<Support>(request.SupportRequest);
            result.Id = request.Id;

            var supportUpdate = allService.Update(result);

            var returnResult = mapper.Map<SupportDetails>(supportUpdate);

            return returnResult;
        }
    }
}
