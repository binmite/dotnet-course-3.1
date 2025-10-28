using Domain.Models;

namespace Domain.Data
{
    public static class InMemoryStorage
    {
        public static List<Author> Authors { get; } = new();
        public static List<Book> Books { get; } = new();
    }
}
