using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.Identity.Client;

namespace WEBAPP_MINIPROJECT.Models
{
    public class ActivityModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ActivityId { get; set; }

        [Required]
        public int account_id { get; set; } // Foreign key reference to AccountModel

        [ForeignKey(nameof(account_id))]
        public virtual AccountModel Account { get; set; }

        public string Username { get; set; }

        [Required]
        public string Title { get; set; }

        public string Detail { get; set; }

        [Required]
        public DateTime ActivityDate { get; set; }

        [Required]
        public DateTime ActivityTime { get; set; }

        public DateTime? ClosingDate { get; set; } // Nullable DateTime

        public DateTime? ClosingTime { get; set; } // Nullable DateTime

        public int MemberCount { get; set; }

        public string ActivityType { get; set; }

    }

    public class ActivityWrapper
    {
        public List<ActivityModel> Activities { get; set; }
    }
}
