using EntityFrameworkCore.Projectables;
using Library.Models;
using Library.Storage;

namespace Library.Query.Projections;

public static class BookExtensions
{    
    [Projectable]
    public static Book ToBook(this book a) => new Book
    {
        id = a.id,
        name = a.name,
        year = a.year,
        isbn = a.isbn,
        issn = a.issn,
        barcode = a.barcode,
        ean = a.ean,
        author = a.author,
        website = a.website,
        active_borrow_count = a.borrows.Count(b => b.end == null)
    };
}