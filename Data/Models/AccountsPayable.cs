using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LedgerSync.Data.Models
{
    public class AccountsPayable
    {
        [Key]
        public int PayableId { get; set; }

        [Required]
        public int StoreId { get; set; }

        [Required]
        [MaxLength(100)]
        public string SupplierName { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountPaid { get; set; } = 0;

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Partial, Paid

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("StoreId")]
        public Store Store { get; set; } = null!;

        public ICollection<PayablePayment> Payments { get; set; } = new List<PayablePayment>();
    }
}
