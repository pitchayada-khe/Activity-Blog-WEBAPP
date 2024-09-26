using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WEBAPP_MINIPROJECT.Models
{
    public class NotificationModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("noti_id")]
        public int NotiId { get; set; }

        [Required]
        [Column("noti_type")]
        [StringLength(50)]
        public string NotiType { get; set; }

        [Column("message")]
        public string Message { get; set; }

        [Column("create_at")]
        public DateTime CreateAt { get; set; } = DateTime.Now;

        [ForeignKey("Activity")]
        [Column("activity_id")]
        public int? ActivityId { get; set; }

        // Navigation property
        public virtual ActivityModel Activity { get; set; }

        //[NotMapped]
        //public string TimeAgo
        //{
        //    get
        //    {
        //        var timeSpan = DateTime.Now - CreateAt;

        //        if (timeSpan.TotalDays >= 30)
        //        {
        //            var months = (int)(timeSpan.TotalDays / 30);
        //            return $"{months} months ago";
        //        }
        //        else if (timeSpan.TotalDays >= 1)
        //        {
        //            var days = (int)timeSpan.TotalDays;
        //            return $"{days} days ago";
        //        }
        //        else if (timeSpan.TotalHours >= 1)
        //        {
        //            var hours = (int)timeSpan.TotalHours;
        //            return $"{hours} hours ago";
        //        }
        //        else if (timeSpan.TotalMinutes >= 1)
        //        {
        //            var minutes = (int)timeSpan.TotalMinutes;
        //            return $"{minutes} mintues ago";
        //        }
        //        else
        //        {
        //            return "less than one minute";
        //        }
        //    }
        //}
    }

    public class NotificationViewModel
    {
        public int NotiId { get; set; }
        public string ProfileImg { get; set; }
        public string NotiType { get; set; }
        public string Message { get; set; }
        public DateTime CreateAt { get; set; }

        public string TimeAgo
        {
            get
            {
                var timeSpan = DateTime.Now - CreateAt;

                if (timeSpan.TotalDays >= 30)
                {
                    var months = (int)(timeSpan.TotalDays / 30);
                    return $"{months} months ago";
                }
                else if (timeSpan.TotalDays >= 1)
                {
                    var days = (int)timeSpan.TotalDays;
                    return $"{days} days ago";
                }
                else if (timeSpan.TotalHours >= 1)
                {
                    var hours = (int)timeSpan.TotalHours;
                    return $"{hours} hours ago";
                }
                else if (timeSpan.TotalMinutes >= 1)
                {
                    var minutes = (int)timeSpan.TotalMinutes;
                    return $"{minutes} mintues ago";
                }
                else
                {
                    return "less than one minute";
                }
            }
        }
    }
}
