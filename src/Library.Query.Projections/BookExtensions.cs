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
        name = a.name.ToMultiString(),
        barcode = a.barcode,
        ean = a.ean,
        isbn = a.isbn,
        created_at = a.created_at,
        updated_at = a.updated_at,
    };
}