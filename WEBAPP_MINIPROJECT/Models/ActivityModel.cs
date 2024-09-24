using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WEBAPP_MINIPROJECT.Models;

namespace WEBAPP_MINIPROJECT.Models
{
    public class ActivityModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        [Column("activity_id")]
        public int activity_id { get; set; }

        [ForeignKey("Account")]
        [Column("account_id")]
        public int account_id { get; set; }
        public virtual AccountModel Account { get; set; }
        public virtual ICollection<CommentModel> Comment { get; set; }

        [Required]
        [Column("title")]
        public string Title { get; set; }

        [Column("detail")]
        public string Detail { get; set; }

        [Required]
        [Column("activity_date")]
        public DateTime ActivityDate { get; set; }

        [Required]
        [Column("activity_time")]
        public TimeSpan ActivityTime { get; set; }

        [Column("closing_date")]
        public DateTime? ClosingDate { get; set; } // Nullable DateTime

        [Column("closing_time")]
        public TimeSpan? ClosingTime { get; set; } // Nullable DateTime

        [Required]
        [Column("member_count")]
        public int MemberCount { get; set; }

        [Required]
        [Column("activity_type")]
        public string ActivityType { get; set; }

        [Column("member_joined_count")]
        public int? MemberJoinedCount { get; set; }

        [Column("status_closing")]
        public bool StatusClosing { get; set; }

        public ActivityModel() { }

        public ActivityModel(string title, string detail, string username, string profileImg, DateTime activityDate, TimeSpan activityTime, DateTime? closingDate, TimeSpan? closingTime, int memberCount, string activityType, int memberJoinedCount, bool statusClosing)
        {
            Title = title;
            Detail = detail;
            ActivityDate = activityDate;
            ActivityTime = activityTime;
            ClosingDate = closingDate;
            ClosingTime = closingTime;
            MemberCount = memberCount;
            MemberJoinedCount = memberJoinedCount;
            ActivityType = activityType;
            StatusClosing = statusClosing;
        }

        public string TimeUntilActivity
        {
            get
            {
                if (ClosingDate.HasValue && ClosingTime.HasValue)
                {
                    var closingDateTime = ClosingDate.Value.Add(ClosingTime.Value);

                    var timeDiff = closingDateTime - DateTime.Now;
                    if (timeDiff.TotalMinutes <= 0)
                        return "ปิดรับสมัคร";
                    else if (timeDiff.TotalMinutes < 60)
                        return $"{Math.Floor(timeDiff.TotalMinutes)} นาทีที่เหลือ";
                    else if (timeDiff.TotalHours < 24)
                        return $"{Math.Floor(timeDiff.TotalHours)} ชั่วโมงที่เหลือ";
                    else
                        return $"{Math.Floor(timeDiff.TotalDays)} วันที่เหลือ";
                }
                else
                {
                    return "ข้อมูลปิดกิจกรรมไม่ครบถ้วน";
                }
            }
        }

        public class ActivityWrapper
        {
            public List<ActivityModel> Activity { get; set; }
        }
    }

    public class ActivityRequest
    {
        public string Title { get; set; }
        public string Detail { get; set; }
        public DateTime ActivityDate { get; set; }
        public TimeSpan ActivityTime { get; set; }
        public DateTime? ClosingDate { get; set; }
        public TimeSpan? ClosingTime { get; set; }
        public int MemberCount { get; set; }
        public int? MemberJoinedCount { get; set; }
        public bool StatusClosing { get; set; }
        public int account_id { get; set; }
        public string ActivityType { get; set; }
    }

}
