using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Request;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Commands
{
    public record AddFamilyCommand(CreateFamilyRequest familyRequest) : IRequest<FamilyDetails>;

    public class AddFamilyHandler(IAllService<Family> allService, IMapper mapper) : IRequestHandler<AddFamilyCommand, FamilyDetails>
    {
        private readonly IAllService<Family> allService = allService;
        private readonly IMapper mapper = mapper;
        private new List<string> allowedExtenstions = [".jpg", ".png"];
        private long maxAllowedPosterSize = 1048576;

        public async Task<FamilyDetails> Handle(AddFamilyCommand request, CancellationToken cancellationToken)
        {
            if(request.familyRequest.Photo is not null)
            {
                if (!allowedExtenstions.Contains(Path.GetExtension(request.familyRequest.Photo.FileName).ToLower()))
                    throw new InvalidOperationException("Not Allowed Extensions");

                if (request.familyRequest.Photo.Length > maxAllowedPosterSize)
                    throw new InvalidOperationException("Max Allowed Size is 1MB");

                using var dateStream = new MemoryStream();
                await request.familyRequest.Photo.CopyToAsync(dateStream, cancellationToken);
            }


            var result = mapper.Map<Family>(request.familyRequest);
            //result.Image = dateStream.ToArray();

            var family = await allService.Add(result);

            var returnResult = mapper.Map<FamilyDetails>(family);

            return returnResult;
        }
    }
}
