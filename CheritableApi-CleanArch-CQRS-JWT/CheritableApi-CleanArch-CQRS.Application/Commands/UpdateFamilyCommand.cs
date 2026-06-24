using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands
{
    public record UpdateFamilyCommand(int id, UpdateFamilyRequest FamilyRequest) : IRequest<FamilyDetails>;
    
    public class UpdateFamilyHandler(IAllService<Family> allService, IMapper mapper) : IRequestHandler<UpdateFamilyCommand, FamilyDetails>
    {
        private readonly IAllService<Family> allService = allService;
        private readonly IMapper mapper = mapper;
        private new List<string> allowedExtenstions = [".jpg", ".png"];
        private long maxAllowedPosterSize = 1048576;

        public async Task<FamilyDetails> Handle(UpdateFamilyCommand request, CancellationToken cancellationToken)
        {
            var result = mapper.Map<Family>(request.FamilyRequest);
            result.Id = request.id;

            if (request.FamilyRequest.Photo is not null)
            {
                if (!allowedExtenstions.Contains(Path.GetExtension(request.FamilyRequest.Photo.FileName).ToLower()))
                    throw new InvalidOperationException("Not Allowed Extensions");

                if (request.FamilyRequest.Photo.Length > maxAllowedPosterSize)
                    throw new InvalidOperationException("Max Allowed Size is 1MB");

                using var dateStream = new MemoryStream();
                await request.FamilyRequest.Photo.CopyToAsync(dateStream, cancellationToken);

                //result.Image = dateStream.ToArray();
            }

            var familyUpdate = allService.Update(result);

            var returnResult = mapper.Map<FamilyDetails>(familyUpdate);

            return returnResult;
        }
    }
}
