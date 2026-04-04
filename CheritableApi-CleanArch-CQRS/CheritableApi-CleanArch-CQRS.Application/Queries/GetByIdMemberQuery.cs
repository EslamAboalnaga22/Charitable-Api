using AutoMapper;
using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Core.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS.Application.Queries
{
    public record GetByIdMemberQuery(int id) : IRequest<MemberDetails>;

    public class GetByIdMemberHandler(IAllService<Member> allService, IMapper mapper) : IRequestHandler<GetByIdMemberQuery, MemberDetails>
    {
        private readonly IAllService<Member> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<MemberDetails> Handle(GetByIdMemberQuery request, CancellationToken cancellationToken)
        {
            var member = await allService.GetById(request.id);

            var result = mapper.Map<MemberDetails>(member);

            return result;

        }
    }
}
