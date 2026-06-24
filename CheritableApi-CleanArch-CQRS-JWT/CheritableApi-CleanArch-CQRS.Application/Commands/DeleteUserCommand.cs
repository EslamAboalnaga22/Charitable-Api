using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands
{
    public record DeleteUserCommand(int id) : IRequest<UserDetails>;

    public class DeleteUserHandler(IAllService<ApplicationUser> allService, IMapper mapper) : IRequestHandler<DeleteUserCommand, UserDetails>
    {
        private readonly IAllService<ApplicationUser> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<UserDetails> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var member = await allService.GetById(request.id);

            allService.Delete(member);

            var returnResult = mapper.Map<UserDetails>(member);

            return returnResult;
        }
    }
}
