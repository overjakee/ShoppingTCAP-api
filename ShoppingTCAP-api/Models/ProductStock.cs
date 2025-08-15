using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ShoppingTCAP_api.Models
{
    public class ProductStock
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; }

        public int Quantity { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } 

        [JsonIgnore]
        public Product Product { get; set; }
    }
}
