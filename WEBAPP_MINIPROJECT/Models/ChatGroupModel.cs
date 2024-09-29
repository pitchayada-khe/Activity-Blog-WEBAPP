using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WEBAPP_MINIPROJECT.Models
{
    public class ChatGroupModel
    {
        public int chatgroup_id { get; set; }

        [Required]
        [ForeignKey("Activity")]
        public int activity_id { get; set; }

        public virtual ICollection<ChatMessageModel> ChatMessage { get; set; }
        public virtual ICollection<ChatGroupMemberModel> ChatGroupMember { get; set; }

        public virtual ActivityModel Activity { get; set; }
    }

    public class ChatGroupViewModel
    {
        public int GroupID { get; set; }
        public string GroupImg { get; set; }
        public string GroupName { get; set; }
    }
}