using EntityFrameworkCore.Projectables;
using Library.Models;
using Library.Storage;

namespace Library.Query.Projections;

public static class BookExtensions
{    
    [Projectable]
    public static Book ToBook(this book a) => new Book
    {
        name = a.name.ToMultiString(),
        year = a.year,
        book_writer = a.book_writer,
        isbn = a.issn,
        issn = a.isbn,
        barcode = a.barcode,
        ean = a.ean,
        
    };
    
    public static book ToBook(this Book a) => new book
    {
        name = a.name.ToMultiString(),
        isbn = a.issn,
        issn = a.isbn,
        barcode = a.barcode,
        ean = a.ean,
    };
}