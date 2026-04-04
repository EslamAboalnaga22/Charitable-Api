using CharitableApi_UOW.DataService.Data;
using CharitableApi_UOW.DataService.Repositories.Interfaces;
using CharitableApi_UOW.Entities.DbSets;
using System;
using System.Collections.Generic;
using System.Text;

namespace CharitableApi_UOW.DataService.Repositories
{
    public class FamilyRepo(AppDbContext context) : GenericRepository<Family>(context), IFamilyRepository
    {
    }
}
