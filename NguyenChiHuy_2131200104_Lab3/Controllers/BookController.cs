using Microsoft.AspNetCore.Mvc;
using NguyenChiHuy_2131200104_Lab3.Models;


namespace NguyenChiHuy_2131200104_Lab3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        static List<Book> listOfBook = new List<Book>()
        {
            new Book(1, "To Kill a Mockingbird", "Harper Lee", 1960, "Fiction") ,
            new Book(2, "1984", "George Orwell", 1949, "Dystopian"),
            new Book(3, "The Great Gatsby!", "F. Scott Fitzgerald", 1925, "Classic")
        };

        [HttpGet]
        public List<Book> GetAllBooks()
        {
            return listOfBook;
        }

        [HttpGet("{id}")]
        public ActionResult<Book> GetBookByID(int id)
        {
            var result = listOfBook.FirstOrDefault(b => b.Id == id);
            return result == null ? NotFound($"Book with ID {id} not found.") : Ok(result);
        }

        [HttpPost]
        public void AddBook([FromBody] Book newBook)
        {
            listOfBook.Add(newBook);
        }

        [HttpPut("{id}")]
        public ActionResult UpdateBook(int id, [FromBody] Book updatedBook)
        {
            var bookToUpdate = listOfBook.FirstOrDefault(b => b.Id == id);
            if (bookToUpdate != null)
            {
                bookToUpdate.Title = updatedBook.Title;
                bookToUpdate.Author = updatedBook.Author;
                bookToUpdate.Year = updatedBook.Year;
                bookToUpdate.Genre = updatedBook.Genre;
                return Ok($"Book with ID {id} has been updated.");
            }
            return NotFound($"Book with ID {id} not found.");
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteBook(int id)
        {
            var bookToDelete = listOfBook.FirstOrDefault(b => b.Id == id);
            if (bookToDelete != null)
            {
                listOfBook.Remove(bookToDelete);
                return Ok($"Book with ID {id} has been deleted.");
            }
            return NotFound($"Book with ID {id} not found.");
        }
    }
}
