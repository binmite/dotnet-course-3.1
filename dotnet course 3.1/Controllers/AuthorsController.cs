using Application.DTOs;
using Application.Implementation.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_course_3._1.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorService _authorService;

        public AuthorsController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [HttpGet]
        public IActionResult GetAll() 
            => Ok(_authorService.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var author = _authorService.GetById(id);
            return author is null ? NotFound() : Ok(author);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateAuthorDto dto)
        {
            var created = _authorService.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CreateAuthorDto dto)
        {
            var success = _authorService.Update(id, dto);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _authorService.Delete(id);
            return success ? NoContent() : NotFound();
        }
    }
}
