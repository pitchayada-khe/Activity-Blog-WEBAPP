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
        public DbSet<NotificationModel> Notification { get; set; }
        public DbSet<NotiRecipientModel> NotiRecipient { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // config account
            modelBuilder.Entity<AccountModel>()
                .HasKey(a => a.account_id);

            // config activity
            modelBuilder.Entity<ActivityModel>()
                .HasKey(a => a.activity_id);

            modelBuilder.Entity<ActivityModel>()
                .HasOne(a => a.Account)
                .WithMany(b => b.Activity)
                .HasForeignKey(a => a.account_id);

            // config comment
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

            // config notification
            modelBuilder.Entity<NotificationModel>()
                .HasKey(n => n.NotiId);

            modelBuilder.Entity<NotificationModel>()
                .HasOne(n => n.Activity)
                .WithMany()
                .HasForeignKey(n => n.ActivityId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ActivityModel>()
                .ToTable("Activity")  // Ensure this is the correct table name
                .HasKey(a => a.activity_id);

            // config notirecipient
            modelBuilder.Entity<NotiRecipientModel>()
               .HasKey(nr => nr.NotiReciptId);

            modelBuilder.Entity<NotiRecipientModel>()
                .HasOne(nr => nr.Notification)
                .WithMany()
                .HasForeignKey(nr => nr.NotiId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if Notification is deleted

            modelBuilder.Entity<NotiRecipientModel>()
                .HasOne(nr => nr.Account)
                .WithMany() // Assuming no navigation property back to NotiRecipientModel in AccountModel
                .HasForeignKey(nr => nr.AccountId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if Account is deleted

            base.OnModelCreating(modelBuilder);
        }
    }
}