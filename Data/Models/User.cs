using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LedgerSync.Data.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Role { get; set; } = string.Empty; // SuperAdmin, Manager, FinanceAdmin, Cashier

        [MaxLength(150)]
        public string? Email { get; set; }

        public int? StoreId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        [ForeignKey("StoreId")]
        public Store? Store { get; set; }

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<Shift> Shifts { get; set; } = new List<Shift>();
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
        public ICollection<ProductMovement> ProductMovements { get; set; } = new List<ProductMovement>();
    }
}
