using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands
{
    public record DeleteFamilyCommand(int id) : IRequest<FamilyDetails>;

    public class DeleteFamilyHandler(IAllService<Family> allService, IMapper mapper) : IRequestHandler<DeleteFamilyCommand, FamilyDetails>
    {
        private readonly IAllService<Family> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<FamilyDetails> Handle(DeleteFamilyCommand request, CancellationToken cancellationToken)
        {
            var family = await allService.GetById(request.id);

            var familyUpdate = allService.Delete(family);

            var returnResult = mapper.Map<FamilyDetails>(family);

            return returnResult;
        }
    }
}
