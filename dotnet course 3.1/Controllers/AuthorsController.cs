using dotnet_course_3._1.Data;
using dotnet_course_3._1.Models;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_course_3._1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll() => Ok(InMemoryStorage.Authors);

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var author = InMemoryStorage.Authors.FirstOrDefault(a => a.Id == id);
            return author is null ? NotFound() : Ok(author);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Author author)
        {
            author.Id = InMemoryStorage.Authors.Count + 1;
            InMemoryStorage.Authors.Add(author);
            return CreatedAtAction(nameof(GetById), new { id = author.Id }, author);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Author updated)
        {
            var author = InMemoryStorage.Authors.FirstOrDefault(a => a.Id == id);
            if (author is null) return NotFound();

            author.Name = updated.Name;
            author.DateOfBirth = updated.DateOfBirth;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var author = InMemoryStorage.Authors.FirstOrDefault(a => a.Id == id);
            if (author is null) return NotFound();

            InMemoryStorage.Authors.Remove(author);
            return NoContent();
        }
    }
}
