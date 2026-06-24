using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CharitableApi_Simple.Services
{
    public class MonthlyReocrdService(AppDbContext context) : IAllService<MonthlyRecord>
    {
        private readonly AppDbContext context = context;

        public async Task<IEnumerable<MonthlyRecord>> GetAll()
        {
            return await context.MonthlyRecords
                .Include(m => m.ApplicationUser)
                .ToListAsync();
        }

        public async Task<MonthlyRecord> GetById(int id)
        {
            return await context.MonthlyRecords
                .Include(m => m.ApplicationUser)
                .SingleOrDefaultAsync(x => x.Id == id);
        }
        public async Task<decimal> GetAmount()
        {
            return await context.MonthlySupports.Select(x => x.Amount).SumAsync();
        }
        public async Task<MonthlyRecord> Add(MonthlyRecord monthlyRecord)
        {
            await context.AddAsync(monthlyRecord);

            context.SaveChanges();

            return monthlyRecord;
        }

        public MonthlyRecord Update(MonthlyRecord monthlyRecord)
        {
            context.Update(monthlyRecord);

            context.SaveChanges();

            return monthlyRecord;
        }

        public MonthlyRecord Delete(MonthlyRecord monthlyRecord)
        {
            context.Remove(monthlyRecord);

            context.SaveChanges();

            return monthlyRecord;
        }
    }
}
