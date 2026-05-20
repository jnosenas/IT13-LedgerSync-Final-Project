using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LedgerSync.Data.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionId { get; set; }

        [Required]
        public int StoreId { get; set; }

        [Required]
        public int CashierId { get; set; }

        public int? CustomerId { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountTendered { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Change { get; set; }

        [Required]
        [MaxLength(20)]
        public string PaymentMethod { get; set; } = string.Empty; // Cash, GCash, Maya

        public int? ShiftId { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Completed"; // Completed, Cancelled

        [ForeignKey("StoreId")]
        public Store Store { get; set; } = null!;

        [ForeignKey("CashierId")]
        public User Cashier { get; set; } = null!;

        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }

        [ForeignKey("ShiftId")]
        public Shift? Shift { get; set; }

        public ICollection<TransactionItem> TransactionItems { get; set; } = new List<TransactionItem>();
    }
}
