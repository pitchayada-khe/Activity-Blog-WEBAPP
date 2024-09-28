namespace WEBAPP_MINIPROJECT.Models
{
    public class ChatGroupMemberModel
    {
        public int chatgroup_id { get; set; }
        public int account_id { get; set; }

        // Navigation properties for related ChatGroup and Account
        public virtual ChatGroupModel ChatGroup { get; set; }
        public virtual AccountModel Account { get; set; }
    }
}
