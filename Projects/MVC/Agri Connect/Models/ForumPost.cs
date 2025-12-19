using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Agri_Connect.Models
{
    public class ForumPost
    {
        [Key]
        public int PostId { get; set; }
        [Required]
        [StringLength(25)]
        [DisplayName("Topic")]
        public string PostTopic { get; set; }
        [Required]
        [StringLength(200)]
        [DisplayName("Message")]
        public string PostMessage { get; set; }
        [Required]
        [DisplayName("Date(In Words!)")]
        public DateOnly PostDate { get; set; }
        public ForumPost()
        {
            
        }
    }
}
