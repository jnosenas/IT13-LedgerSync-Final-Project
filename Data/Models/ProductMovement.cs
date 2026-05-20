using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LedgerSync.Data.Models
{
    public class ProductMovement
    {
        [Key]
        public int MovementId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public int StoreId { get; set; }

        [Required]
        [MaxLength(20)]
        public string MovementType { get; set; } = string.Empty; // "Stock In", "Stock Out", "Adjustment"

        [Required]
        public int Quantity { get; set; }

        [Required]
        public int PreviousStock { get; set; }

        [Required]
        public int NewStock { get; set; }

        [MaxLength(500)]
        public string? Reason { get; set; }

        [Required]
        public int MovedBy { get; set; }

        [Required]
        public DateTime MovedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("ProductId")]
        public Product Product { get; set; } = null!;

        [ForeignKey("StoreId")]
        public Store Store { get; set; } = null!;

        [ForeignKey("MovedBy")]
        public User MovedByUser { get; set; } = null!;
    }
}
