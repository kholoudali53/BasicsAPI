using System.ComponentModel.DataAnnotations.Schema;

namespace BasicsAPI.Data.Models
{
    public class Items
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public double Price { get; set; }
        public string? Notes { get; set; }
        public byte[]? Image { get; set; }

        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public Category Category { get; set; } // Navigation property to Category
    }
}
