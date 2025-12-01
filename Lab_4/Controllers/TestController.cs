using Lab_4.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab_4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly LibraryDataContext _libraryDataContext;

        public TestController(LibraryDataContext libraryDataContext)
        {
            _libraryDataContext = libraryDataContext;
        }

        [HttpGet("db")]
        public async Task<IActionResult> TestDB()
        {
            try
            {
                await _libraryDataContext.Database.CanConnectAsync();
                return Ok("Database connected OK!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
