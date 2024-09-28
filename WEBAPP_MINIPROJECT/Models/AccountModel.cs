using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;

namespace WEBAPP_MINIPROJECT.Models
{
    public class AccountModel
    {
        [Key]
        public int account_id { get; set; }

        [Required]
        public string Email { get; set; }
        [Column("username")]
        public string Username { get; set; }
        public string Password { get; set; }

        [Column("profile_img")]
        public string ProfileImg { get; set; }


        public virtual ICollection<ActivityModel> Activity { get; set; }
        public virtual ICollection<CommentModel> Comment { get; set; }
        public virtual ICollection<ChatMessageModel> ChatMessage { get; set; }
        public virtual ICollection<ChatGroupMemberModel> ChatGroupMember { get; set; }


        public AccountModel() { }

        public AccountModel(string email, string username, string password, string profile_img)
        {
            Email = email;
            Username = username;
            Password = password;
            ProfileImg = profile_img;
        }
    }
}