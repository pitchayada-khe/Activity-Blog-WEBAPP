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

    public ActivityModel() { }

    public ActivityModel(string title, string detail, DateTime activityDate, TimeSpan activityTime, DateTime? closingDate, TimeSpan? closingTime, int memberCount, string activityType, int memberJoinedCount)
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
    }


    public class ActivityWrapper
    {
        public List<ActivityModel> Activity { get; set; }
    }
}