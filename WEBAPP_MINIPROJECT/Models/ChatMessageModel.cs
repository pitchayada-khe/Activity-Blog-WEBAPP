namespace WEBAPP_MINIPROJECT.Models
{
    public class ChatMessageModel
    {
        public int message_id { get; set; }
        public int chatgroup_id { get; set; }
        public int account_id { get; set; }
        public string message { get; set; }
        public DateTime timestamp { get; set; }

        // Navigation properties for related ChatGroup and Account
        public virtual ChatGroupModel ChatGroup { get; set; }
        public virtual AccountModel Account { get; set; }
    }
}
