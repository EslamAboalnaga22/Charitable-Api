using AutoMapper;
using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Core.Response;
using MediatR;

namespace CheritableApi_CleanArch_CQRS_JWT.Application.Queries
{
    public record GetAllUsersQuery(int PageNumber = 1, int FamilyId=0) : IRequest<IEnumerable<UserDetails>>;

    public class GetAllUserssHandler(IAllService<ApplicationUser> allService, IMapper mapper) : IRequestHandler<GetAllUsersQuery, IEnumerable<UserDetails>>
    {
        private readonly IAllService<ApplicationUser> allService = allService;
        private readonly IMapper mapper = mapper;

        public async Task<IEnumerable<UserDetails>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            //var members = await allService.GetAll();

            //var result = mapper.Map<IEnumerable<UserDetails>>(members);

            //var familiesIds = members.Select(x => x.FamilyId).Distinct().ToList();

            //// Pagination 
            //var pageSize = 3;
            //var totalCount = result.Count();

            //var Count = Math.Ceiling(totalCount / (decimal)pageSize);

            //if (request.PageNumber < 0)
            //{
            //    result?.FirstOrDefault().UsersPages = Count;

            //    return result.Take(pageSize);
            //}

            //if (familiesIds.Contains((int)request.FamilyId))
            //{
            //    var UsersWithFamilyId = members.Where(x => x.Family.Id == request.FamilyId);

            //    var result1 = mapper.Map<IEnumerable<UserDetails>>(UsersWithFamilyId);

            //    var page1 = result.Skip((request.PageNumber - 1) * pageSize)
            //    .Take(pageSize);

            //    page1?.FirstOrDefault().UsersPages = Count;

            //    return result1;
            //}

            //var page = result.Skip((request.PageNumber - 1) * pageSize)
            //                .Take(pageSize);

            //page?.FirstOrDefault().UsersPages = Count;

            //return page;

           
            var membersQuery = await allService.GetAll();        

            if (request.FamilyId > 0)
            {
                membersQuery = membersQuery.Where(x => x.FamilyId == request.FamilyId);
            }

            var totalCount = membersQuery.Count();
            var pageSize = 3;
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;

            var pagedMembers = membersQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var result = mapper.Map<List<UserDetails>>(pagedMembers);

            if (result.Any())
            {
                result.First().UsersPages = totalPages;
            }

            return result;
        }
    }
}
