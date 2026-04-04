using System;
using System.Collections.Generic;
using System.Text;

namespace CharitableApi_UOW.DataService.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IFamilyRepository Families { get; }
        IMemberRepository Members { get; }
        IMonthlyRecordRepository MonthlyRecords { get; }
        ISupportRepository Supports { get; }
        IMonthlySupportRepository MonthlySupports { get; }
        IDonationRepository Donations { get; }
        IExpenseRepository Expenses { get; }


        Task<bool> CompleteAsync();
    }
}
