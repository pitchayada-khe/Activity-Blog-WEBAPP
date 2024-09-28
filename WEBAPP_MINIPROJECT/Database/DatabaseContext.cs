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
        public DbSet<ChatGroupModel> ChatGroup { get; set; }
        public DbSet<ChatGroupMemberModel> ChatGroupMember { get; set; }
        public DbSet<ChatMessageModel> ChatMessage { get; set; }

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

            // config ChatGroup
            modelBuilder.Entity<ChatGroupModel>()
                .HasKey(cg => cg.chatgroup_id);

            modelBuilder.Entity<ChatGroupModel>()
                .HasOne(cg => cg.Activity)
                .WithMany()
                .HasForeignKey(cg => cg.activity_id)
                .OnDelete(DeleteBehavior.Cascade);

            // config ChatGroupMember
            modelBuilder.Entity<ChatGroupMemberModel>()
                .HasKey(cgm => new { cgm.chatgroup_id, cgm.account_id });

            modelBuilder.Entity<ChatGroupMemberModel>()
                .HasOne(cgm => cgm.ChatGroup)
                .WithMany()
                .HasForeignKey(cgm => cgm.chatgroup_id)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if ChatGroup is deleted

            modelBuilder.Entity<ChatGroupMemberModel>()
                .HasOne(cgm => cgm.Account)
                .WithMany()
                .HasForeignKey(cgm => cgm.account_id)
                .OnDelete(DeleteBehavior.Cascade);

            // config ChatMessage
            modelBuilder.Entity<ChatMessageModel>()
                .HasKey(cm => cm.message_id);

            modelBuilder.Entity<ChatMessageModel>()
                .HasOne(cm => cm.ChatGroup)
                .WithMany() // Assuming no navigation property back to ChatMessage in ChatGroupModel
                .HasForeignKey(cm => cm.chatgroup_id)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if ChatGroup is deleted

            modelBuilder.Entity<ChatMessageModel>()
                .HasOne(cm => cm.Account)
                .WithMany() // Assuming no navigation property back to ChatMessage in AccountModel
                .HasForeignKey(cm => cm.account_id)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }
}