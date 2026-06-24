using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CheritableApi_CleanArch_CQRS_JWT.Infrastructure.Services
{
    public class UserSerivce(AppDbContext context) : IAllService<ApplicationUser>
    {
        private readonly AppDbContext context = context;

        public async Task<IEnumerable<ApplicationUser>> GetAll()
        {
            return await context.Users.ToListAsync();
        }

        public async Task<ApplicationUser> GetById(int id)
        {
            return await context.Users.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
        }
        public async Task<ApplicationUser> Add(ApplicationUser member)
        {
            await context.AddAsync(member);

            context.SaveChanges();

            return member;
        }

        public ApplicationUser Update(ApplicationUser member)
        {
            context.Update(member);

            context.SaveChanges();

            return member;
        }

        public ApplicationUser Delete(ApplicationUser member)
        {
            context.Remove(member);

            context.SaveChanges();

            return member;
        }

        public Task<decimal> GetAmount()
        {
            throw new NotImplementedException();
        }
    }
}
