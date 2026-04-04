using CharitableApi_Simple.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CharitableApi_UOW.DataService.Repositories.Interfaces
{
    public interface IMonthlyRecordRepository : IGenericRepository<MonthlyRecord>
    {
        decimal GetSumAmount();
    }
}
