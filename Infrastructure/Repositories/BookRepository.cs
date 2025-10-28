using Domain.Data;
using Domain.Models;

namespace Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        public IEnumerable<Book> GetAll() => InMemoryStorage.Books;

        public Book? GetById(int id) =>
            InMemoryStorage.Books.FirstOrDefault(b => b.Id == id);

        public void Add(Book book)
        {
            book.Id = InMemoryStorage.Books.Count + 1;

            InMemoryStorage.Books.Add(book);
        }

        public void Update(Book book)
        {
            var existing = GetById(book.Id);
            
            if (existing is null) 
                return;
            
            existing.Title = book.Title;
            existing.PublishedYear = book.PublishedYear;
            existing.AuthorId = book.AuthorId;
        }

        public void Delete(Book book) 
            => InMemoryStorage.Books.Remove(book);
    }

}
