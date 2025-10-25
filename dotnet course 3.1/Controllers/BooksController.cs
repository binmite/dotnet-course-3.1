using dotnet_course_3._1.Data;
using dotnet_course_3._1.Models;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_course_3._1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll() => Ok(InMemoryStorage.Books);

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var book = InMemoryStorage.Books.FirstOrDefault(b => b.Id == id);
            return book is null ? NotFound() : Ok(book);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
                return BadRequest("Название книги не может быть пустым.");

            book.Id = InMemoryStorage.Books.Count + 1;
            InMemoryStorage.Books.Add(book);
            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Book updated)
        {
            var book = InMemoryStorage.Books.FirstOrDefault(b => b.Id == id);
            if (book is null) return NotFound();

            if (string.IsNullOrWhiteSpace(updated.Title))
                return BadRequest("Название книги не может быть пустым.");

            book.Title = updated.Title;
            book.PublishedYear = updated.PublishedYear;
            book.AuthorId = updated.AuthorId;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var book = InMemoryStorage.Books.FirstOrDefault(b => b.Id == id);
            if (book is null) return NotFound();

            InMemoryStorage.Books.Remove(book);
            return NoContent();
        }
    }
}
