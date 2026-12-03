using NordicRCCAPI.Models;
using Microsoft.AspNetCore.Mvc;


namespace NordicRCCAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
 
        private readonly NordicRCC_Context _context;


        public BooksController(NordicRCC_Context context)
        {
            _context = context;

            _context.Database.EnsureCreated();
        }


        [HttpGet]
        public IEnumerable<Book> GetBooks()
        {
            return _context.Books.ToArray();
        }

        [HttpGet, Route("{id}")]
        public ActionResult<Book> GetBookById(int id)
        {
            var book = _context.Books.FirstOrDefault(x => x.Id == id);
            if (book == null)
                return NotFound();
            return Ok(book);
        }

        [HttpPost]
        public ActionResult<Book> AddBook(Book newBook)
         {
            if (newBook == null)
                return BadRequest();

            _context.Books.Add(newBook);
            _context.SaveChanges();
            var antal = _context.Books.Count();
            return CreatedAtAction(nameof(GetBookById), new { id = newBook.Id }, newBook);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, Book updatedBook)
        {
            var book = _context.Books.FirstOrDefault(x => x.Id == id);
            if (book == null)
                return NotFound();

            book.Id = updatedBook.Id;
            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.YearPublished = updatedBook.YearPublished;
            _context.Books.Update(book);
            _context.SaveChanges();


            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            var book = _context.Books.FirstOrDefault(x => x.Id == id);
            if (book == null)
                return NotFound();

            _context.Books.Remove(book);
            _context.SaveChanges();

            return NoContent();
        }


    }
}
