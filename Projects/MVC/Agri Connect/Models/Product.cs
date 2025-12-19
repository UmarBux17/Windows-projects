using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Agri_Connect.Models
{
    public class Product
    {
        
        [Key]
        public int ProductId { get; set; }
        [Required]
        [StringLength(50)]
        [DisplayName("Your Product Name")]
        public string ProductName { get; set; }
        [Required]
        [StringLength(200)]
        [DisplayName("Description")]
        public string ProductDescription { get; set; }
        [Required]
        [DisplayName("Date(In Words!)")]
        public DateOnly ProductDate { get; set; }
        [Required]
        [StringLength(20)]
        [DisplayName("Price")]

        public string ProductPrice { get; set; }
        [Required]
        [Phone]
        [StringLength(15)]
        [DisplayName("Phone No.")]
        public string ProductOwner { get; set; }

        public Product()
        {
            
        }
    }
}
