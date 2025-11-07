using System.ComponentModel.DataAnnotations;

namespace kashop.Models
{
    public class Category
    {
        public int Id { get; set; }
        [MinLength(3)]
        [Required]
        [MaxLength(15)]
        public string Name { get; set; }
        public List<Product> Products { get; set; } = new List<Product>();
    }
}
