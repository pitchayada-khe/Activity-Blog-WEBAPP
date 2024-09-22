//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;
//using WEBAPP_MINIPROJECT.Migrations;

//namespace WEBAPP_MINIPROJECT.Models
//{
//    public class ChatGroupMemberModel
//    {
//        [Key]
//        public int id { get; set; }

//        [Required]
//        [ForeignKey("ChatGroup")]
//        public int group_id { get; set; }

//        [Required]
//        [ForeignKey("Account")]
//        public int account_id { get; set; }

//        public virtual ChatGroupModel ChatGroup { get; set; }
//        public virtual Account Account { get; set; }
//    }
//}
