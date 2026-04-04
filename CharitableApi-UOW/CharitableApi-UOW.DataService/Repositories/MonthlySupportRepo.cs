using CharitableApi_Simple.Models;
using CharitableApi_UOW.DataService.Data;
using CharitableApi_UOW.DataService.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CharitableApi_UOW.DataService.Repositories
{
    public class MonthlySupportRepo(AppDbContext context) : GenericRepository<MonthlySupport>(context), IMonthlySupportRepository
    {
    }
}
