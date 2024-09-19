using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System.Collections.Generic;
using System.Reflection.Emit;
using WEBAPP_MINIPROJECT.Migrations;
using WEBAPP_MINIPROJECT.Models;

namespace WEBAPP_MINIPROJECT.Database
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {

        }

        public DbSet<AccountModel> Account { get; set; }
        public DbSet<ActivityModel> Activity { get; set; }
        public DbSet<JoinActivityModel> JoinActivity { get; set; }
        //public DbSet<ChatGroupModel> ChatGroup { get; set; }
        //public DbSet<ChatGroupMemberModel> ChatGroupMember { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AccountModel>()
                .HasKey(a => a.account_id);

            //modelBuilder.Entity<Account>()
            //    .HasMany(a => a.DownOperations)
            //    .WithOne()
            //    .HasForeignKey("account_id");

            modelBuilder.Entity<ActivityModel>()
                .Property(a => a.activity_id).HasColumnName("activity_id"); 

            modelBuilder.Entity<ActivityModel>()
                .HasOne(a => a.Account)
                .WithMany(b => b.Activities)
                .HasForeignKey(a => a.account_id);

            //modelBuilder.Entity<ChatGroupModel>()
            //    .HasKey(c => c.group_id);

            //modelBuilder.Entity<ChatGroupMemberModel>()
            //    .HasKey(c => c.id);

            //modelBuilder.Entity<ChatGroupMemberModel>()
            //    .HasOne(c => c.Account)
            //    .WithMany()
            //    .HasForeignKey(c => c.account_id);

            base.OnModelCreating(modelBuilder);
        }
    }
}
