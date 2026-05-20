using System.ComponentModel.DataAnnotations;

namespace LedgerSync.Data.Models
{
    public class Store
    {
        [Key]
        public int StoreId { get; set; }

        [Required]
        [MaxLength(100)]
        public string StoreName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string OwnerName { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string ContactNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string SubscriptionStatus { get; set; } = "Active"; // Active, Pending, Suspended, Expired

        [MaxLength(20)]
        public string SubscriptionPlan { get; set; } = string.Empty; // Basic, Pro, Enterprise

        public DateTime? SubscriptionExpiryDate { get; set; }

        public string? PaymentProofPath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<User> Users { get; set; } = new List<User>();
        public ICollection<Product> Products { get; set; } = new List<Product>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<Shift> Shifts { get; set; } = new List<Shift>();
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
        public ICollection<AccountsPayable> AccountsPayables { get; set; } = new List<AccountsPayable>();
        public ICollection<ProductMovement> ProductMovements { get; set; } = new List<ProductMovement>();
    }
}
