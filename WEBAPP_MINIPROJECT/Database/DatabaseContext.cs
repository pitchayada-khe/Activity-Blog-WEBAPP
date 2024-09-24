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
        public DbSet<CommentModel> Comment { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AccountModel>()
                .HasKey(a => a.account_id);

            modelBuilder.Entity<ActivityModel>()
                .HasKey(a => a.activity_id);

            modelBuilder.Entity<ActivityModel>()
                .HasOne(a => a.Account)
                .WithMany(b => b.Activity)
                .HasForeignKey(a => a.account_id);

            modelBuilder.Entity<CommentModel>()
                .HasKey(c => c.comment_id);

            modelBuilder.Entity<CommentModel>()
                .HasOne(c => c.Activity)
                .WithMany(a => a.Comment)
                .HasForeignKey(c => c.activity_id);

            modelBuilder.Entity<CommentModel>()
                .HasOne(c => c.Account)
                .WithMany(a => a.Comment)
                .HasForeignKey(c => c.commenter_id);

            base.OnModelCreating(modelBuilder);
        }
    }
}
