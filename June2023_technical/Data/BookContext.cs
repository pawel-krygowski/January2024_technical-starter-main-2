using Microsoft.EntityFrameworkCore;
using BookManagementApp.Models;  // Upewnij się, że masz poprawnie zdefiniowany model Book

namespace BookManagementApp.Data
{
    public class BookContext : DbContext
    {
        public BookContext(DbContextOptions<BookContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }  // DbSet reprezentujący tabelę książek
    }
}
