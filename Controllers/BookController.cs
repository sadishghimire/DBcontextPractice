using DBcontextpractice.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions; 

namespace DBcontextpractice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController: ControllerBase
    {
        private readonly AppDBcontext _context;

        public BookController(AppDBcontext context)
        {
            _context= context;
        }

        [HttpGet("")]
        public async Task<IActionResult> GetBooks()
        {
            var books = await _context.Books.ToListAsync();
            
            return Ok(books);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetBookById([FromRoute] int id)
        {
            var result = await _context.Books.FindAsync(id);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
        [HttpGet("{name}")]
        public async Task<IActionResult> GetBookbyNameAsync([FromRoute] string name)
        {
            var result = await _context.Books.FirstAsync(x=> x.Title == name);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateBook([FromBody] Book model)
        {
            _context.Books.Add(model);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
