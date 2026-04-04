using CharitableApi_Simple.Models;
using CharitableApi_UOW.DataService.Data;
using CharitableApi_UOW.DataService.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CharitableApi_UOW.DataService.Repositories
{
    public class SupportRepo(AppDbContext context) : GenericRepository<Support>(context), ISupportRepository
    {
    }
}
