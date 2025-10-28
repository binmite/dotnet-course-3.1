using Application.DTOs;

namespace Application.Implementation.Interfaces
{
    public interface IAuthorService
    {
        IEnumerable<AuthorDto> GetAll();
        
        AuthorDto? GetById(int id);
        
        AuthorDto Create(CreateAuthorDto dto);
        
        bool Update(int id, CreateAuthorDto dto);
        
        bool Delete(int id);
    }
}
