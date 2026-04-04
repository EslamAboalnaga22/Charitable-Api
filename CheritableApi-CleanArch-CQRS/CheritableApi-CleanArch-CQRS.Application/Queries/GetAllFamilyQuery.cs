using AutoMapper;
using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Core.Response;
using MediatR;
using Serilog;

namespace CheritableApi_CleanArch_CQRS.Application.Queries
{
    public record GetAllFamilyQuery() : IRequest<IEnumerable<FamilyDetails>>;
   
    public class GetAllFamilyHandler(IAllService<Family> allService, IMapper mapper) : IRequestHandler<GetAllFamilyQuery, IEnumerable<FamilyDetails>>
    {
        private readonly IAllService<Family> allService = allService ;
        private readonly IMapper mapper = mapper ;

        public async Task<IEnumerable<FamilyDetails>> Handle(GetAllFamilyQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var families = await allService.GetAll();
                Log.Information("Return All Family");

                if (families is null)
                    throw new ArgumentNullException();

                var result = mapper.Map<IEnumerable<FamilyDetails>>(families);
                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable To get");
                throw;
            }

        }
    }
}
