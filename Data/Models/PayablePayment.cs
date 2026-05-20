using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LedgerSync.Data.Models
{
    public class PayablePayment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int PayableId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountPaid { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [MaxLength(200)]
        public string Notes { get; set; } = string.Empty;

        [ForeignKey("PayableId")]
        public AccountsPayable AccountsPayable { get; set; } = null!;
    }
}
