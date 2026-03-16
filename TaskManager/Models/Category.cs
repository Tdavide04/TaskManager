using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Description { get; set; } // nullable: colonna NULL nel DB

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int UserId { get; set; } // Foreign key to User
        [ValidateNever]
        public User User { get; set; } = null!; // Navigation property to User
        [ValidateNever]
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}
