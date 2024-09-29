namespace WEBAPP_MINIPROJECT.Models
{
    public class ChatMessageModel
    {
        public int message_id { get; set; }
        public int chatgroup_id { get; set; }
        public int account_id { get; set; }
        public string message { get; set; }
        public DateTime timestamp { get; set; }

        public virtual ChatGroupModel ChatGroup { get; set; }
        public virtual AccountModel Account { get; set; }
    }

    public class ChatMessageViewModel
    {
        public string ProfileImg { get; set; }
        public string Username { get; set; }
        public string Message { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsCurrentUser { get; set; }
    }
}