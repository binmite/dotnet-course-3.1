using Application.DTOs;
using Application.Implementation.Interfaces;
using Domain.Models;
using Infrastructure.Repositories;

namespace Application.Implementation.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repo;

        public BookService(IBookRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<BookDto> GetAll() =>
            _repo.GetAll()
                .Select(b => 
                    new BookDto 
                    { 
                        Id = b.Id, 
                        Title = b.Title 
                    });

        public BookDto? GetById(int id)
        {
            var book = _repo.GetById(id);

            return book is null 
                ? null 
                : new BookDto 
                    { Id = book.Id, 
                        Title = book.Title 
                    };
        }

        public BookDto? Create(CreateBookDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title)) 
                return null;

            var book = new Book
            {
                Title = dto.Title,
                PublishedYear = dto.PublishedYear,
                AuthorId = dto.AuthorId
            };

            _repo.Add(book);

            return new BookDto { Id = book.Id, Title = book.Title };
        }

        public bool Update(int id, CreateBookDto dto)
        {
            var book = _repo.GetById(id);

            if (book is null || string.IsNullOrWhiteSpace(dto.Title)) 
                return false;

            book.Title = dto.Title;
            book.PublishedYear = dto.PublishedYear;
            book.AuthorId = dto.AuthorId;
            
            _repo.Update(book);
            
            return true;
        }

        public bool Delete(int id)
        {
            var book = _repo.GetById(id);
            
            if (book is null) return false;
            
            _repo.Delete(book);
            
            return true;
        }
    }

}
