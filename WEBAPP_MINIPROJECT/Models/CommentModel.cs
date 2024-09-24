using System;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WEBAPP_MINIPROJECT.Models
{
    public class CommentModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int comment_id { get; set; }

        [Required]
        [ForeignKey("Activity")]
        public int activity_id { get; set; }

        [Required]
        [Column("comment_txt")]
        public string? comment_txt { get; set; }

        [Required]
        public DateTime create_at { get; set; }

        [Required]
        [ForeignKey("Account")]
        public int commenter_id { get; set; }

        // Navigation properties
        public virtual ActivityModel Activity { get; set; }
        public virtual AccountModel Account { get; set; }

    }

    public class CommentRequest
    {
        public int activityId { get; set; }
        public string commentText { get; set; }
        public string createAt { get; set; }
        public int commenterId { get; set; }
    }

}
