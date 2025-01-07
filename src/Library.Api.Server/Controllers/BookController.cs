using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Library.Api.Server.Utils;
using Library.Models;
using Library.Query.Projections;
using Library.Storage;
using Library.Storage.Extensions;

namespace Library.Api.Server.Controllers;

[Route("book")]
public class BookController : ControllerBase
{
    private readonly AppDbContext db;

    public BookController(AppDbContext db)
    {
        this.db = db;
    }

    [HttpGet]
    public Task<Pagination<Book>> All(bool? enabled = null, string? query = null)
    {
        return this.Paginate(
            db.books
                .Where(a => enabled == null )
                .Where(a => query == null 
                    || EF.Functions.Like(a.name, $"%{query}%")
                    || EF.Functions.Like(a.author, $"%{query}%")
                    || EF.Functions.Like(a.isbn, $"%{query}%")
                )
            , a => a.Select(a => a.ToBook())
        );
    }

    [HttpGet("{id}")]
    public async Task<Book> get(int id)
    {
        return await db.books
            .Where(a => a.id == id)
            .Select(a => a.ToBook())
            .SingleAsync();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task delete(int id)
    {
        await db.books
            .Where(a => a.id == id)
            .ExecuteDeleteAsync();
    }

    [Authorize(Roles = "Admin")]
    [HttpPut]
    [HttpPatch("{id}")]
    public async Task<Book> upsert(int? id, [FromBody] Book Book)
    {
        book book;

        if (id == null)
        {
            book = new book()
            {
                created_at = DateTimeOffset.UtcNow
            };

            db.books.Add(book);
        }
        else
        {
            book = await db.books
                .SingleAsync(a => a.id == id);

            book.updated_at = DateTimeOffset.UtcNow;
        }

        book.name = Book.name;
        
        book.author = Book.author;
        book.year = Book.year;
        book.barcode = Book.barcode;
        book.ean = Book.ean;
        book.isbn = Book.isbn;
        book.issn = Book.issn;
        book.website = Book.website;
        
        await db.SaveChangesAsync();

        return await get(book.id);
    }
}