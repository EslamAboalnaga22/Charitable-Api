using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands
{
    public record DeleteSupportCommand(int Id) : IRequest<SupportDetails>;

    public class DeleteSupportHandler(IAllService<Support> allService, IMapper mapper) : IRequestHandler<DeleteSupportCommand, SupportDetails>
    {
        private readonly IAllService<Support> allService = allService;
        private readonly IMapper mapper = mapper;
        public async Task<SupportDetails> Handle(DeleteSupportCommand request, CancellationToken cancellationToken)
        {
            var support = await allService.GetById(request.Id);

            allService.Delete(support);

            var returnResult = mapper.Map<SupportDetails>(support);

            return returnResult;
        }
    }

}
