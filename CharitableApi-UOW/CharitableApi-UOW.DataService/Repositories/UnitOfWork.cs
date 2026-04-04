using CharitableApi_Simple.Models;
using CharitableApi_UOW.DataService.Data;
using CharitableApi_UOW.DataService.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CharitableApi_UOW.DataService.Repositories
{
    public class UnitOfWork(AppDbContext context) : IUnitOfWork
    {
        private readonly AppDbContext context = context;

        public IFamilyRepository Families { get; private set; } = new FamilyRepo(context);

        public IMemberRepository Members { get; private set; } = new MemberRepo(context);

        public IMonthlyRecordRepository MonthlyRecords { get; private set; } = new MonthlyReocrdRepo(context);

        public ISupportRepository Supports { get; private set; } = new SupportRepo(context);

        public IMonthlySupportRepository MonthlySupports { get; private set; } = new MonthlySupportRepo(context);

        public IDonationRepository Donations { get; private set; } = new DonationRepo(context);

        public IExpenseRepository Expenses { get; private set; } = new ExpenseRepo(context);

        public async Task<bool> CompleteAsync()
        {
            var result = await context.SaveChangesAsync();

            return result > 0;
        }

        public void Dispose()
        {
            context.Dispose();
        }
    }
}
