using CharitableApi_Simple.Data;
using CharitableApi_Simple.Models;
using Microsoft.EntityFrameworkCore;

namespace CharitableApi_Simple.Services
{
    public class FamilyService(AppDbContext context) : IFamilyService
    {
        private readonly AppDbContext context = context;

        public async Task<IEnumerable<Family>> GetAll()
        {
            return await context.Families.ToListAsync();
        }

        public async Task<Family> GetById(int id)
        {
            return await context.Families.SingleOrDefaultAsync(f => f.Id == id);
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
    }
}
