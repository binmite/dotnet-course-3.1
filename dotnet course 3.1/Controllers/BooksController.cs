using Application.DTOs;
using Application.Implementation.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_course_3._1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public IActionResult GetAll() 
            => Ok(_bookService.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var book = _bookService.GetById(id);

            return book is null ? NotFound() : Ok(book);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateBookDto dto)
        {
            var created = _bookService.Create(dto);

            return created is null
                ? BadRequest("Название книги не может быть пустым.")
                : CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CreateBookDto dto)
        {
            var success = _bookService.Update(id, dto);

            return success ? NoContent() : BadRequest("Название книги не может быть пустым или книга не найдена.");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _bookService.Delete(id);

            return success ? NoContent() : NotFound();
        }
    }
}