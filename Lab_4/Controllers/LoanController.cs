using Lab_4.Models;
using Lab_4.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab_4.Models.DTO;
using Microsoft.AspNetCore.Authorization;

namespace Lab_4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {
        private readonly LibraryDataContext _context;

        public LoanController(LibraryDataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Loan>>> GetAllAsync(
            [FromQuery] int? userId = null,
            [FromQuery] int? status = null,
            [FromQuery] DateTime? loanDateFrom = null,
            [FromQuery] DateTime? loanDateTo = null)
        {
            var query = _context.Loans
                .Include(l => l.Book)
                .Include(l => l.User)
                .Where(l => !l.IsDeleted)
                .AsQueryable();

            if (userId.HasValue)
            {
                query = query.Where(l => l.UserId == userId.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(l => l.Status == status.Value);
            }

            if (loanDateFrom.HasValue)
            {
                query = query.Where(l => l.LoanDate >= loanDateFrom.Value);
            }

            if (loanDateTo.HasValue)
            {
                query = query.Where(l => l.LoanDate <= loanDateTo.Value);
            }

            var loans = await query.ToListAsync();
            return Ok(loans);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Loan>> GetByIdAsync(int id)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.User)
                .FirstOrDefaultAsync(l => l.LoanId == id && !l.IsDeleted);

            if (loan == null)
            {
                return NotFound($"Cannot find Loan with id {id}");
            }
            return Ok(loan);
        }

        [HttpPost]
        public async Task<ActionResult<Loan>> AddAsync(
            [FromBody] LoanCreateDTO dto)
        {
            var book = await _context.Books.FindAsync(dto.BookId);

            if (book == null)
            {
                return NotFound($"Book with id {dto.BookId} not found");
            }

            if (book.AvailableCopies <= 0)
            {
                return BadRequest("No available copies for this book");
            }

            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null)
            {
                return NotFound($"User with id {dto.UserId} not found");
            }

            var loan = new Loan
            {
                UserId = dto.UserId,
                BookId = dto.BookId,
                LoanDate = DateTime.UtcNow,
                DueDate = dto.DueDate,
                Status = 0,
                IsDeleted = false
            };

            book.AvailableCopies -= 1;
            _context.Books.Update(book);

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                loan.LoanId,
                loan.UserId,
                loan.BookId,
                BookTitle = book.Title,
                loan.LoanDate,
                loan.DueDate
            });

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] DateTime returnDate)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.LoanId == id && !l.IsDeleted);

            if (loan == null)
            {
                return NotFound($"Cannot find Loan with id {id}");
            }

            if (loan.Status == 1)
            {
                return BadRequest("This loan has already been returned");
            }

            loan.ReturnDate = returnDate;
            loan.Status = 1;

            if (loan.Book != null)
            {
                loan.Book.AvailableCopies += 1;
                _context.Books.Update(loan.Book);
            }

            _context.Loans.Update(loan);
            await _context.SaveChangesAsync();

            return Ok(loan);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.LoanId == id && !l.IsDeleted);

            if (loan == null)
            {
                return NotFound($"Cannot find Loan with id {id}");
            }

            if (loan.Status == 0 && loan.Book != null)
            {
                loan.Book.AvailableCopies += 1;
                _context.Books.Update(loan.Book);
            }

            loan.IsDeleted = true;

            _context.Loans.Update(loan);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("history")]
        [Authorize(Policy = "MinimumMembership")]
        public IActionResult GetLoanHistory()
        {
            return Ok(new { Message = "Loan history for long-term member" });
        }
    }
}