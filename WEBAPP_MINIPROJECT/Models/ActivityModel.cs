using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WEBAPP_MINIPROJECT.Models;

public class ActivityModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

    [Column("activity_id")]
    public int activity_id { get; set; }

    [ForeignKey("Account")]
    [Column("account_id")]
    public int account_id { get; set; }
    public AccountModel? Account { get; set; }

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
    public DateTime ActivityTime { get; set; }

    [Column("closing_date")]
    public DateTime? ClosingDate { get; set; } // Nullable DateTime

    [Column("closing_time")]
    public DateTime? ClosingTime { get; set; } // Nullable DateTime

    [Required]
    [Column("member_count")]
    public int MemberCount { get; set; }

    [Required]
    [Column("activity_type")]
    public string ActivityType { get; set; }

    [Column("member_joined_count")]
    public int? MemberJoinedCount { get; set; }

    [Required]
    [Column("create_at")]
    public DateTime CreateAt { get; set; } = DateTime.Now;

    public ActivityModel() { }

    public ActivityModel(string title, string detail, DateTime activityDate, DateTime activityTime, DateTime? closingDate, DateTime? closingTime, int memberCount, string activityType, int memberJoinedCount, DateTime createAt)
    {
        Title = title;
        Detail = detail;
        ActivityDate = activityDate;
        ActivityTime = activityTime;
        ClosingDate = closingDate;
        ClosingTime = closingTime;
        MemberCount = memberCount;
        ActivityType = activityType;
        MemberJoinedCount = memberJoinedCount;
        CreateAt = createAt;
    }

    public string TimeUntilActivity
    {
        get
        {
            if (ClosingDate.HasValue && ClosingTime.HasValue)
            {
                // เนื่องจาก ClosingTime เป็น DateTime แล้ว เราสามารถใช้ค่า TimeOfDay แทน
                var closingDateTime = new DateTime(
                    ClosingDate.Value.Year,
                    ClosingDate.Value.Month,
                    ClosingDate.Value.Day,
                    ClosingTime.Value.Hour,
                    ClosingTime.Value.Minute,
                    ClosingTime.Value.Second
                );

                var timeDiff = closingDateTime - DateTime.Now;
                if (timeDiff.TotalMinutes < 1)
                    return "กำลังจะเริ่ม";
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
