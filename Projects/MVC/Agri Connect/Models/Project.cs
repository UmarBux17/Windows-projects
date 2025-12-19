using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Agri_Connect.Models
{
    public class Project
    {
        [Key]
        public int ProjectId { get; set; }
        [Required]
        [StringLength(50)]
        [DisplayName("Name of Project")]
        public string ProjectName { get; set; }
        [Required]
        [StringLength(700)]
        [DisplayName("Project Description")]
        public string ProjectDescription { get; set; }
        [Required]
        [Phone]
        [StringLength(15)]
        [DisplayName("Project Owner Contact No.")]
        public string ProjectOwner { get; set; }

        public Project()
        {
            
        }
    }
}
