using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LedgerSync.Data.Models
{
    public class Expense
    {
        [Key]
        public int ExpenseId { get; set; }

        [Required]
        public int StoreId { get; set; }

        [Required]
        public int ManagerId { get; set; }

        [Required]
        public DateTime ExpenseDate { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(50)]
        public string Category { get; set; } = string.Empty; // Utilities, Supplies, Rent, Miscellaneous

        [Required]
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("StoreId")]
        public Store Store { get; set; } = null!;

        [ForeignKey("ManagerId")]
        public User Manager { get; set; } = null!;
    }
}
