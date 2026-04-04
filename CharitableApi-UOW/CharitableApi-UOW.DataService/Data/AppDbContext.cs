using CharitableApi_Simple.Models;
using CharitableApi_UOW.Entities.DbSets;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CharitableApi_UOW.DataService.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public virtual DbSet<Family> Families { get; set; }
        public virtual DbSet<Member> Members { get; set; }
        public virtual DbSet<MonthlyRecord> MonthlyRecords { get; set; }
        public virtual DbSet<Donation> Donations { get; set; }
        public virtual DbSet<Expense> Expenses { get; set; }
        public virtual DbSet<Support> Supports { get; set; }
        public virtual DbSet<MonthlySupport> MonthlySupports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Member>()
                .HasOne(f => f.Family)
                .WithMany(m => m.Members)
                .HasForeignKey(f => f.FamilyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MonthlyRecord>()
                .HasOne(m => m.Member)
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
