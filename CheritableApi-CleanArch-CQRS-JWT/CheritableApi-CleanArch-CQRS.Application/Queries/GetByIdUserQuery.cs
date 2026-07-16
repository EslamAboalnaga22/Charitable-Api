using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;
using System.Security.Claims;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetByIdUserQuery(int id) : IRequest<UserDetails>;

    public class GetByIdUserHandler(IAllService<ApplicationUser> allService, IMapper mapper) : IRequestHandler<GetByIdUserQuery, UserDetails>
    {
        private readonly IAllService<ApplicationUser> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<UserDetails> Handle(GetByIdUserQuery request, CancellationToken cancellationToken)
        {
            var member = await allService.GetById(request.id);
            
            var result = mapper.Map<UserDetails>(member);

            return result;

        }
    }
}
