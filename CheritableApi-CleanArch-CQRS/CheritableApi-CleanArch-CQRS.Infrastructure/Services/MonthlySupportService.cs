using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CharitableApi_Simple.Services
{
    public class MonthlySupportService(AppDbContext context) : IAllService<MonthlySupport>
    {
        private readonly AppDbContext context = context;

        public async Task<IEnumerable<MonthlySupport>> GetAll()
        {
            return await context.MonthlySupports
                .Include(s => s.Support)
                .ToListAsync();
        }

        public async Task<MonthlySupport> GetById(int id)
        {
            return await context.MonthlySupports
                .Include(s => s.Support)
                .SingleOrDefaultAsync(x => x.Id == id);
        }
        public async Task<MonthlySupport> Add(MonthlySupport monthlySupport)
        {
            await context.AddAsync(monthlySupport);

            context.SaveChanges();

            return monthlySupport;
        }

        public MonthlySupport Update(MonthlySupport monthlySupport)
        {
            context.Update(monthlySupport);

            context.SaveChanges();

            return monthlySupport;
        }

        public MonthlySupport Delete(MonthlySupport monthlySupport)
        {
            context.Remove(monthlySupport);

            context.SaveChanges();

            return monthlySupport;
        }
    }
}
