using Library.Api.Server.Utils;
using Library.Models;
using Library.Query.Projections;
using Library.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
                .Where(a => enabled == null)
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
        book.qty = Book.qty ?? 0;

        book.author = Book.author;
        book.location = Book.location; //Bulunduğu Dolap
        book.fixture = Book.fixture; //Demirbaş Numarası
        book.page_count = Book.page_count; //Sayfa Sayısı
        book.year = Book.year;
        book.ean = Book.ean;
        book.isbn = Book.isbn;
        book.issn = Book.issn;
        book.website = Book.website;

        book.barcode_id = Book.barcode?.id; // Barkod seçmeli
        book.category_id = Book.category?.id; //Türü
        book.publisher_id = Book.publisher?.id; //Yayın Evi
        book.book_language_id = Book.book_language?.id
            ?? throw new InvalidOperationException("Book Language is required!"); //Dil

        book.photocopy = Book.photocopy; //Fotokopiye Verilemez
        book.loan = Book.loan; //Ödünç Verilemez
        book.vip = Book.vip; //VIP

        //Adeti

        await db.SaveChangesAsync();

        return await get(book.id);
    }
}