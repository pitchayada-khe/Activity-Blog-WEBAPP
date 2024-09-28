using System.Collections.Generic;

namespace WEBAPP_MINIPROJECT.Models
{
    public class ChatGroupModel
    {
        public int chatgroup_id { get; set; }
        public int activity_id { get; set; }

        // Navigation property for related ChatMessages
        public virtual ICollection<ChatMessageModel> ChatMessages { get; set; }

        // Navigation property for related ChatGroupMembers
        public virtual ICollection<ChatGroupMemberModel> ChatGroupMembers { get; set; }

        // Navigation property to related Activity
        public virtual ActivityModel Activity { get; set; }
    }
}
