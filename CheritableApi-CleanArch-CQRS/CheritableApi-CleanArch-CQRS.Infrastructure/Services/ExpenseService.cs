using CheritableApi_CleanArch_CQRS.Core.Interfaces;
using CheritableApi_CleanArch_CQRS.Core.Models;
using CheritableApi_CleanArch_CQRS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CharitableApi_Simple.Services
{
    public class ExpenseService(AppDbContext context) : IAllService<Expense>
    {
        private readonly AppDbContext context = context;

        public async Task<IEnumerable<Expense>> GetAll()
        {
            return await context.Expenses.ToListAsync();
        }

        public async Task<Expense> GetById(int id)
        {
            return await context.Expenses.SingleOrDefaultAsync(x => x.Id == id);
        }
        public async Task<Expense> Add(Expense expense)
        {
            await context.AddAsync(expense);

            context.SaveChanges();

            return expense;
        }

        public Expense Update(Expense expense)
        {
            context.Update(expense);

            context.SaveChanges();

            return expense;
        }

        public Expense Delete(Expense expense)
        {
            context.Remove(expense);

            context.SaveChanges();

            return expense;
        }
    }
}
