using CheritableApi_CleanArch_CQRS_JWT.Core.Interfaces;
using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using CheritableApi_CleanArch_CQRS_JWT.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CharitableApi_Simple.Services
{
    public class DonationService(AppDbContext context) : IAllService<Donation>
    {
        private readonly AppDbContext context = context;

        public async Task<IEnumerable<Donation>> GetAll()
        {
            return await context.Donations.ToListAsync();
        }

        public async Task<Donation> GetById(int id)
        {
            return await context.Donations.SingleOrDefaultAsync(x => x.Id == id);
        }
        public async Task<decimal> GetAmount()
        {
            return await context.Donations.Select(x => x.Amount).SumAsync();
        }
        public async Task<Donation> Add(Donation donation)
        {
            await context.AddAsync(donation);

            context.SaveChanges();

            return donation;
        }

        public Donation Update(Donation donation)
        {
            context.Update(donation);

            context.SaveChanges();

            return donation;
        }

        public Donation Delete(Donation donation)
        {
            context.Remove(donation);

            context.SaveChanges();

            return donation;
        }
    }
}
