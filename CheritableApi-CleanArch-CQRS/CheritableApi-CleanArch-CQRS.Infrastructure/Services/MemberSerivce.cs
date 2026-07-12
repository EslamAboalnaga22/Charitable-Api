using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CheritableApi_CleanArch_CQRS.Infrastructure.Services
{
    public class MemberSerivce(AppDbContext context) : IAllService<Member>
    {
        private readonly AppDbContext context = context;

        public async Task<IEnumerable<Member>> GetAll()
        {
            return await context.Members.ToListAsync();
        }

        public async Task<Member> GetById(int id)
        {
            return await context.Members.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
        }
        public async Task<Member> Add(Member member)
        {
            await context.AddAsync(member);

            context.SaveChanges();

            return member;
        }

        public Member Update(Member member)
        {
            context.Update(member);

            context.SaveChanges();

            return member;
        }

        public Member Delete(Member member)
        {
            context.Remove(member);

            context.SaveChanges();

            return member;
        }
    }
}
