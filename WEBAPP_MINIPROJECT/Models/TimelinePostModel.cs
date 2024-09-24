namespace WEBAPP_MINIPROJECT.Models
{
    public class ActivityViewModel
    {
        public int ActivityId { get; set; }
        public string Title { get; set; }
        public string Detail { get; set; }
        public string Username { get; set; }
        public string ProfileImg { get; set; }
        public DateTime ActivityDate { get; set; }
        public TimeSpan ActivityTime { get; set; }
        public DateTime? ClosingDate { get; set; }
        public TimeSpan? ClosingTime { get; set; }
        public int MemberCount { get; set; }
        public string ActivityType { get; set; }
        public int? MemberJoinedCount { get; set; }
        public bool StatusClosing { get; set; }

        public class TimelinePostModel() { }

        public string TimeUntilActivity
        {
            get
            {
                if (ClosingDate.HasValue && ClosingTime.HasValue)
                {
                    var closingDateTime = ClosingDate.Value.Add(ClosingTime.Value);

                    var timeDiff = closingDateTime - DateTime.Now;
                    if (timeDiff.TotalMinutes <= 0)
                        return "closed activity";
                    else if (timeDiff.TotalMinutes < 60)
                        return $"{Math.Floor(timeDiff.TotalMinutes)} minutes left";
                    else if (timeDiff.TotalHours < 24)
                        return $"{Math.Floor(timeDiff.TotalHours)} hours left";
                    else
                        return $"{Math.Floor(timeDiff.TotalDays)} days left";
                }
                else
                {
                    return "Incomplete activity closure information";
                }
            }
        }
    }
}