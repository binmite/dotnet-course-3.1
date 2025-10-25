using dotnet_course_3._1.Models;

namespace dotnet_course_3._1.Data
{
    public static class InMemoryStorage
    {
        public static List<Author> Authors { get; } = new();
        public static List<Book> Books { get; } = new();
    }
}
