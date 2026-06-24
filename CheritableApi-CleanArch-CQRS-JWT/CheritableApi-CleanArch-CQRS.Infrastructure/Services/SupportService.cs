using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CharitableApi_Simple.Services
{
    public class SupportService(AppDbContext context) : IAllService<Support>
    {
        private readonly AppDbContext context = context;

        public async Task<IEnumerable<Support>> GetAll()
        {
            return await context.Supports
                .Include(m => m.MonthlySupports)
                .ToListAsync();
        }

        public async Task<Support> GetById(int id)
        {
            return await context.Supports
                .Include(m => m.MonthlySupports)
                .SingleOrDefaultAsync(x => x.Id == id);
        }
        public async Task<Support> Add(Support support)
        {
            await context.AddAsync(support);

            context.SaveChanges();

            return support;
        }

        public Support Update(Support support)
        {
            context.Update(support);

            context.SaveChanges();

            return support;
        }

        public Support Delete(Support support)
        {
            context.Remove(support);

            context.SaveChanges();

            return support;
        }

        public Task<decimal> GetAmount()
        {
            throw new NotImplementedException();
        }
    }
}
