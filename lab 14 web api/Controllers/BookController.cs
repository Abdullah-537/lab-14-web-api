using Microsoft.AspNetCore.Mvc;
using BookStoreAPI.Models;

[ApiController]
[Route("[controller]")] // This will create route: /Books
public class BooksController : ControllerBase
{
    private static List<Book> books = new List<Book>
    {
        new Book { BookId = 1, BookTitle = "C# Basics", Author = "Ali" },
        new Book { BookId = 2, BookTitle = "ASP.NET Core", Author = "Ahmed" }
    };

    // GET: /books
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(books);
    }

    // GET: /books/1
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var book = books.FirstOrDefault(b => b.BookId == id);
        if (book == null)
            return NotFound($"Book with ID {id} not found");

        return Ok(book);
    }

    // POST: /books
    [HttpPost]
    public IActionResult Create([FromBody] Book book)
    {
        if (book == null)
            return BadRequest("Book data is required");

        book.BookId = books.Any() ? books.Max(b => b.BookId) + 1 : 1;
        books.Add(book);
        return CreatedAtAction(nameof(GetById), new { id = book.BookId }, book);
    }

    // PUT: /books/1
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Book updatedBook)
    {
        var book = books.FirstOrDefault(b => b.BookId == id);
        if (book == null)
            return NotFound($"Book with ID {id} not found");

        book.BookTitle = updatedBook.BookTitle;
        book.Author = updatedBook.Author;
        return Ok(book);
    }

    // DELETE: /books/1
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var book = books.FirstOrDefault(b => b.BookId == id);
        if (book == null)
            return NotFound($"Book with ID {id} not found");

        books.Remove(book);
        return NoContent(); // 204 is better for DELETE
    }
}