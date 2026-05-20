using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LedgerSync.Data.Models
{
    public class Shift
    {
        [Key]
        public int ShiftId { get; set; }

        [Required]
        public int StoreId { get; set; }

        [Required]
        public int CashierId { get; set; }

        [Required]
        public DateTime OpenedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ClosedAt { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal OpeningCash { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ClosingCash { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalSales { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal CashSales { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal DigitalSales { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Variance { get; set; }

        [MaxLength(255)]
        public string? VarianceReason { get; set; }

        [Required]
        [MaxLength(10)]
        public string Status { get; set; } = "Open"; // Open, Closed

        [ForeignKey("StoreId")]
        public Store Store { get; set; } = null!;

        [ForeignKey("CashierId")]
        public User Cashier { get; set; } = null!;

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
