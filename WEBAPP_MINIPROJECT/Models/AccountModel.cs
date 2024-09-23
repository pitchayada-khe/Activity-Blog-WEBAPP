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
        public string Email {  get; set; }
        public string? Username { get; set; }
        public string Password { get; set; }

        [Column("profile_img")]
        public string? ProfileImg { get; set; }


        public virtual ICollection<ActivityModel> Activity { get; set; } = new List<ActivityModel>();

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
