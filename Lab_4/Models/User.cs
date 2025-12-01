using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Lab_4.Models
{
    [Table("User")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [MaxLength(200, ErrorMessage = "Full name cannot exceed 200 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Username { get; set; }

        [MaxLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
        public string? Phone { get; set; }

        public string? Address { get; set; }

        [Required]
        [Range(0, 5, ErrorMessage = "Status must be within the valid range (0–5).")]
        public int Status { get; set; } = 0;

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [MaxLength(100)]
        public string? UserCode { get; set; }

        [Required]
        public bool IsLocked { get; set; } = false;

        [Required]
        public bool IsDeleted { get; set; } = false;

        [Required]
        public string Role { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        public string? ActiveCode { get; set; }

        [MaxLength(500)]
        public string? Avatar { get; set; }

        public bool? CanManageCategories { get; set; }

        public bool? EmailConfirmed { get; set; }

        public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}