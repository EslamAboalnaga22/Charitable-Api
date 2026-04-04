using CharitableApi_Simple.Data;
using CharitableApi_Simple.Models;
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
