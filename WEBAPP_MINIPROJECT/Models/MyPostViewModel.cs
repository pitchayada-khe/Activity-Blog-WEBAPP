using System.Collections.Generic;

namespace WEBAPP_MINIPROJECT.Models
{
    public class MyPostViewModel
    {
        public List<MyPostActivityViewModel> CreatedPosts { get; set; }
        public List<MyPostActivityViewModel> JoinedActivities { get; set; }
    }

    public class MyPostActivityViewModel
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
                        return "activity closed";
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

        public string TimeUntilStartActivity
        {
            get
            {
                DateTime activityStart = ActivityDate.Date + ActivityTime;
                TimeSpan timeUntil = activityStart - DateTime.Now;

                if (timeUntil.TotalSeconds < 0)
                {
                    if (timeUntil.TotalDays < -1)
                    {
                        return "activity ended";
                    }
                    return "activity started";
                }

                var timeComponents = new List<string>();

                if (timeUntil.Days > 0)
                {
                    timeComponents.Add($"{timeUntil.Days} days");
                }

                if (timeUntil.Hours > 0)
                {
                    timeComponents.Add($"{timeUntil.Hours} hours");
                }

                if (timeUntil.Minutes > 0)
                {
                    timeComponents.Add($"{timeUntil.Minutes} minutes");
                }

                return timeComponents.Count > 0 ? string.Join(", ", timeComponents) : "less than one minute";
            }
        }
    }
}
