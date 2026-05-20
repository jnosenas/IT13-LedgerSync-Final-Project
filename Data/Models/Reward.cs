using System.ComponentModel.DataAnnotations;

namespace LedgerSync.Data.Models
{
    public class Reward
    {
        [Key]
        public int RewardId { get; set; }

        [Required]
        [MaxLength(100)]
        public string RewardName { get; set; } = string.Empty;

        [Required]
        public int PointsRequired { get; set; }

        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
