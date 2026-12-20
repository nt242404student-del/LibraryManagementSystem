using MenaxhimiBibliotekes.Models;
using Microsoft.EntityFrameworkCore;

namespace MenaxhimiBibliotekes.Data;

public class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Book>()
            .HasIndex(book => book.ISBN)
            .IsUnique();
    }
}
