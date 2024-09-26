using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WEBAPP_MINIPROJECT.Models
{
    public class NotiRecipientModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("noti_recipt_id")]
        public int NotiReciptId { get; set; }

        [Required]
        [ForeignKey("Notification")]
        [Column("noti_id")]
        public int NotiId { get; set; }

        [Required]
        [ForeignKey("Account")]
        [Column("account_id")]
        public int AccountId { get; set; }

        // Navigation properties
        public virtual NotificationModel Notification { get; set; }
        public virtual AccountModel Account { get; set; }
    }
}
