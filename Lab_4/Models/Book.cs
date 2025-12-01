using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Lab_4.Models
{
    [Table("Books")]
    public class Book
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Book title is required.")]
        [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Book code is required.")]
        public string BookCode { get; set; } = string.Empty;

        [MaxLength(255, ErrorMessage = "Publisher name cannot exceed 255 characters.")]
        public string? Publisher { get; set; }

        [Required(ErrorMessage = "Published year is required.")]
        [DataType(DataType.Date)]
        public DateTime PublishedYear { get; set; }

        // --- Foreign Keys ---
        [Required(ErrorMessage = "Category is required.")]
        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Author is required.")]
        [ForeignKey(nameof(Author))]
        public int AuthorId { get; set; }

        // --- Navigation Properties ---
        public virtual Category? Category { get; set; }
        public virtual Author? Author { get; set; }

        // --- Copies ---
        [Required(ErrorMessage = "Total copies is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Total copies cannot be negative.")]
        public int TotalCopies { get; set; }

        [Required(ErrorMessage = "Available copies is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Available copies cannot be negative.")]
        public int AvailableCopies { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [MaxLength(500, ErrorMessage = "Avatar path cannot exceed 500 characters.")]
        public string? Avatar { get; set; }

        [MaxLength(500, ErrorMessage = "PDF path cannot exceed 500 characters.")]
        public string? Pdf { get; set; }

        public bool IsDeleted { get; set; } = false;

        public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();

    }
}