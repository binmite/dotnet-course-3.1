using Application.DTOs;

namespace Application.Implementation.Interfaces
{
    public interface IBookService
    {
        IEnumerable<BookDto> GetAll();
        
        BookDto? GetById(int id);
        
        BookDto? Create(CreateBookDto dto);
        
        bool Update(int id, CreateBookDto dto);
        
        bool Delete(int id);
    }
}
