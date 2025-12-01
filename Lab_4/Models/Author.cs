using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Lab_4.Models
{
    [Table("Authors")]
    public class Author
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AuthorId { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        [MaxLength(100, ErrorMessage = "First name cannot exceed 100 characters.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [MaxLength(100, ErrorMessage = "Last name cannot exceed 100 characters.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [MaxLength(4000, ErrorMessage = "Biography cannot exceed 4000 characters.")]
        public string? Biography { get; set; }

        [MaxLength(100, ErrorMessage = "Nationality cannot exceed 100 characters.")]
        public string? Nationality { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        [MaxLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; } = string.Empty;

        [MaxLength(100, ErrorMessage = "Website cannot exceed 100 characters.")]
        [Url(ErrorMessage = "Invalid website URL format.")]
        public string? Website { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [Required]
        public bool IsActive { get; set; } = true;

        [MaxLength(500, ErrorMessage = "Avatar path cannot exceed 500 characters.")]
        public string? Avatar { get; set; }

        public bool IsDeleted { get; set; } = false;

        public virtual ICollection<Book> Books { get; set; } = new List<Book>();

    
    }
}