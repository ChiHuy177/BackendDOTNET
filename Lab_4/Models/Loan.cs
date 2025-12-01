
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Lab_4.Models
{
    [Table("Loans")]
    public class Loan
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LoanId { get; set; }

        // --- Foreign Keys ---
        [Required(ErrorMessage = "User ID is required.")]
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Book ID is required.")]
        [ForeignKey(nameof(Book))]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Loan date is required.")]
        [DataType(DataType.Date)]
        public DateTime LoanDate { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "Due date is required.")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ReturnDate { get; set; }

        [Required]
        [Range(0, 2, ErrorMessage = "Status must be between 0 (Active), 1 (Returned), or 2 (Overdue).")]
        public int Status { get; set; } = 0;

        public bool IsDeleted { get; set; } = false;

        public virtual Book? Book { get; set; }
        public virtual User? User { get; set; }

    }
}