using Application.DTOs;
using Application.Implementation.Interfaces;
using Domain.Models;
using Infrastructure.Repositories;

namespace Application.Implementation.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _repo;

        public AuthorService(IAuthorRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<AuthorDto> GetAll() =>
            _repo.GetAll().Select(a => new AuthorDto { Id = a.Id, Name = a.Name });

        public AuthorDto? GetById(int id)
        {
            var author = _repo.GetById(id);

            return author is null ? null : new AuthorDto { Id = author.Id, Name = author.Name };
        }

        public AuthorDto Create(CreateAuthorDto dto)
        {
            var author = new Author
            {
                Name = dto.Name,
                DateOfBirth = dto.DateOfBirth
            };

            _repo.Add(author);

            return new AuthorDto { Id = author.Id, Name = author.Name };
        }

        public bool Update(int id, CreateAuthorDto dto)
        {
            var author = _repo.GetById(id);
            
            if (author is null) 
                return false;
            
            author.Name = dto.Name;
            author.DateOfBirth = dto.DateOfBirth;
            
            _repo.Update(author);
            
            return true;
        }

        public bool Delete(int id)
        {
            var author = _repo.GetById(id);
            
            if (author is null) 
                return false;
            
            _repo.Delete(author);
            
            return true;
        }
    }
}
