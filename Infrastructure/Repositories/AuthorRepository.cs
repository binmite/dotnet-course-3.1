using Domain.Data;
using Domain.Models;

namespace Infrastructure.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        public IEnumerable<Author> GetAll() 
            => InMemoryStorage.Authors;

        public Author? GetById(int id) =>
            InMemoryStorage.Authors.FirstOrDefault(a => a.Id == id);

        public void Add(Author author)
        {
            author.Id = InMemoryStorage.Authors.Count + 1;
            InMemoryStorage.Authors.Add(author);
        } 

        public void Update(Author author)
        {
            var existing = GetById(author.Id);

            if (existing is null) 
                return;
            
            existing.Name = author.Name;
            existing.DateOfBirth = author.DateOfBirth;
        }

        public void Delete(Author author) 
            => InMemoryStorage.Authors.Remove(author);
    }

}
