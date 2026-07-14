using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LaptopCart.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        //Product Name
        [Required(ErrorMessage = "Product Name is required")]
        [StringLength(50, MinimumLength = 3)]
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "Only letters are allowed")]
        public string Name { get; set; }
        //Description
        [Required(ErrorMessage = "Description is required")]
        [MaxLength(500)]
        public string Description { get; set; }
        //Price
        [Required(ErrorMessage = "Price is required")]
        [Range(1, 1000000)]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Product Price")]
        public decimal Price { get; set; }
        // Image Path
        [Display(Name = "Product Image")]
        [StringLength(255)]
        public string? ImagePath { get; set; }
        //Created time
        [Display(Name = "Created Date")]
        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        //image file for upload
        [NotMapped]
        [Display(Name = "Upload Product Image")]
        public IFormFile? ImageFile { get; set; }





    }
}
