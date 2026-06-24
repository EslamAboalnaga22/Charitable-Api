using CheritableApi_CleanArch_CQRS_JWT.Core.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CheritableApi_CleanArch_CQRS_JWT.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>(options)
    {

        public DbSet<Family> Families { get; set; }
        //public DbSet<Member> Members { get; set; }
        public DbSet<MonthlyRecord> MonthlyRecords { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Support> Supports { get; set; }
        public DbSet<MonthlySupport> MonthlySupports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ApplicationUser>()
                .HasOne(f => f.Family)
                .WithMany(m => m.ApplicationUsers)
                .HasForeignKey(f => f.FamilyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MonthlyRecord>()
                .HasOne(m => m.ApplicationUser)
                .WithMany(m => m.MonthlyRecords)
                .HasForeignKey(m => m.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MonthlySupport>()
                .HasOne(s => s.Support)
                .WithMany(m => m.MonthlySupports)
                .HasForeignKey(s => s.SupportId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MonthlyRecord>().Property(m => m.Month).HasConversion<string>();

            modelBuilder.Entity<MonthlySupport>().Property(m => m.Month).HasConversion<string>();

            base.OnModelCreating(modelBuilder);
        }
    }
}
