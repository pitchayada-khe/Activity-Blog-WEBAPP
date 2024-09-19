using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using WEBAPP_MINIPROJECT.Models;

namespace WEBAPP_MINIPROJECT.Database
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {

        }

        public DbSet<AccountModel> Account { get; set; }
        public DbSet<ActivityModel> Activities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AccountModel>()
                .HasKey(a => a.account_id);

            modelBuilder.Entity<ActivityModel>()
                .HasKey(a => a.ActivityId);

            modelBuilder.Entity<ActivityModel>()
                .HasOne(a => a.Account)
                .WithMany(b => b.Activities)
                .HasForeignKey(a => a.account_id);
        }
    }
}
