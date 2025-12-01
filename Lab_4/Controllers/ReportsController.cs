using Lab_4.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab_4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly LibraryDataContext _context;
        public ReportsController(LibraryDataContext context)
        {
            _context = context;
        }

        [HttpGet("top-borrowed")]
        [Authorize(Policy = "AdminOrLibrarian")]
        public async Task<IActionResult> GetTopBorrowedBooks(DateTime? fromDate, DateTime? toDate, int top = 10)
        {
            if (!fromDate.HasValue || !toDate.HasValue)
                return BadRequest("Please provide fromDate and toDate.");

            var query = _context.Loans
                .Where(l => !l.IsDeleted && l.LoanDate >= fromDate && l.LoanDate <= toDate)
                .GroupBy(l => new { l.BookId, l.Book.Title })
                .Select(g => new
                {
                    g.Key.BookId,
                    Title = g.Key.Title,
                    BorrowCount = g.Count()
                })
                .OrderByDescending(x => x.BorrowCount)
                .Take(top);

            var result = await query.ToListAsync();
            return Ok(result);
        }
    }
}
