using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WEBAPP_MINIPROJECT.Models;

namespace WEBAPP_MINIPROJECT.Models
{
    public class JoinActivityModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int join_id { get; set; }

        [Required]
        [ForeignKey("Activity")]
        public int activity_id { get; set; }

        [Required]
        [ForeignKey("Account")]
        public int account_id { get; set; }

        //public DateTime join_date { get; set; }

        // Navigation properties
        public virtual ActivityModel Activity { get; set; }
        public virtual AccountModel Account { get; set; }
    }

    public class JoinActivityRequest
    {
        public int join_id { get; set; }
        public int activity_id { get; set; }
        public int account_id { get; set; }
        //public DateTime join_date { get; set; }
    }
}