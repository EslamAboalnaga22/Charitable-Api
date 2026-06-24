using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CheritableApi_CleanArch_CQRS_JWT.Infrastructure.Services
{
    public class FamilyService(AppDbContext context) : IAllService<Family>
    {
        private readonly AppDbContext context = context;

        public async Task<IEnumerable<Family>> GetAll()
        {
            return await context.Families.ToListAsync();
        }

        public async Task<Family> GetById(int id)
        {
            return await context.Families.SingleOrDefaultAsync(x => x.Id == id);
        }
        public async Task<Family> Add(Family family)
        {
            await context.AddAsync(family);

            context.SaveChanges();

            return family;
        }

        public Family Update(Family family)
        {
            context.Update(family);

            context.SaveChanges();

            return family;
        }

        public Family Delete(Family family)
        {
            context.Remove(family);

            context.SaveChanges();

            return family;
        }

        public Task<decimal> GetAmount()
        {
            throw new NotImplementedException();
        }
    }
}
