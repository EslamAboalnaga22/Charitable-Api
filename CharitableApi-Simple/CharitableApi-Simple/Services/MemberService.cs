using CharitableApi_Simple.Data;
using CharitableApi_Simple.Models;
using Microsoft.EntityFrameworkCore;

namespace CharitableApi_Simple.Services
{
    public class MemberService(AppDbContext context) : IMemberService
    {
        private readonly AppDbContext context = context;

        public async Task<IEnumerable<Member>> GetAll()
        {
            return await context.Members
                .Include(f => f.Family)
                .Include(m => m.MonthlyRecords)
                .ToListAsync();
        }

        public async Task<Member> GetById(int id)
        {
            return await context.Members
                .Include(f => f.Family)
                .Include(m => m.MonthlyRecords)
                .SingleOrDefaultAsync(x => x.Id == id);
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
