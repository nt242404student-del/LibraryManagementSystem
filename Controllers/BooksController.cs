using MenaxhimiBibliotekes.Data;
using MenaxhimiBibliotekes.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MenaxhimiBibliotekes.Controllers;

public class BooksController(LibraryDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        var books = dbContext.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            books = books.Where(book =>
                book.Title.Contains(term) ||
                book.Author.Contains(term) ||
                book.Category.Contains(term) ||
                book.ISBN.Contains(term));
        }

        ViewData["Search"] = search;
        ViewData["TotalBooks"] = await dbContext.Books.CountAsync();
        ViewData["AvailableBooks"] = await dbContext.Books.CountAsync(book => book.IsAvailable);

        return View(await books
            .OrderBy(book => book.Title)
            .ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await dbContext.Books.AsNoTracking()
            .FirstOrDefaultAsync(book => book.Id == id.Value);

        return book is null ? NotFound() : View(book);
    }

    public IActionResult Create()
    {
        return View(new Book());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        await ValidateUniqueIsbnAsync(book.ISBN);

        if (!ModelState.IsValid)
        {
            return View(book);
        }

        dbContext.Books.Add(book);
        await dbContext.SaveChangesAsync();
        TempData["SuccessMessage"] = "Book added successfully.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await dbContext.Books.FindAsync(id.Value);
        return book is null ? NotFound() : View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book book)
    {
        if (id != book.Id)
        {
            return NotFound();
        }

        if (!await dbContext.Books.AnyAsync(existing => existing.Id == id))
        {
            return NotFound();
        }

        await ValidateUniqueIsbnAsync(book.ISBN, id);

        if (!ModelState.IsValid)
        {
            return View(book);
        }

        dbContext.Update(book);
        await dbContext.SaveChangesAsync();
        TempData["SuccessMessage"] = "Book updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await dbContext.Books.AsNoTracking()
            .FirstOrDefaultAsync(book => book.Id == id.Value);

        return book is null ? NotFound() : View(book);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await dbContext.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        dbContext.Books.Remove(book);
        await dbContext.SaveChangesAsync();
        TempData["SuccessMessage"] = "Book deleted successfully.";

        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateUniqueIsbnAsync(string isbn, int? excludedBookId = null)
    {
        var duplicateExists = await dbContext.Books.AnyAsync(book =>
            book.ISBN == isbn && (!excludedBookId.HasValue || book.Id != excludedBookId.Value));

        if (duplicateExists)
        {
            ModelState.AddModelError(nameof(Book.ISBN), "A book with this ISBN already exists.");
        }
    }
}
