using AutoMapper;
using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Core.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS.Application.Commands
{
    public record DeleteMemeberCommand(int id) : IRequest<MemberDetails>;

    public class DeleteMemeberHandler(IAllService<Member> allService, IMapper mapper) : IRequestHandler<DeleteMemeberCommand, MemberDetails>
    {
        private readonly IAllService<Member> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<MemberDetails> Handle(DeleteMemeberCommand request, CancellationToken cancellationToken)
        {
            var member = await allService.GetById(request.id);

            allService.Delete(member);

            var returnResult = mapper.Map<MemberDetails>(member);

            return returnResult;
        }
    }
}
