using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace WEBAPP_MINIPROJECT.Models
{
    public class AccountModel
    {
        [Key]
        public int account_id { get; set; }

        [Required]
        public string Email {  get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public virtual ICollection<ActivityModel> Activities { get; set; } = new List<ActivityModel>();

        public AccountModel() { }

        public AccountModel(string email, string username, string password) 
        {
            Email = email;
            Username = username;
            Password = password;
        }
    }
}
