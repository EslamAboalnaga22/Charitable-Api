using CharitableApi_Simple.Models;
using CharitableApi_UOW.DataService.Data;
using CharitableApi_UOW.DataService.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CharitableApi_UOW.DataService.Repositories
{
    public class MonthlyReocrdRepo(AppDbContext context) : GenericRepository<MonthlyRecord>(context), IMonthlyRecordRepository
    {
        public decimal GetSumAmount()
        {
            return dbSet.Sum(x => x.Amount);
        }
    }
}
