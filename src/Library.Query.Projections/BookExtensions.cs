using EntityFrameworkCore.Projectables;
using Library.Models;
using Library.Storage;

namespace Library.Query.Projections;

public static class BookExtensions
{
    [Projectable(NullConditionalRewriteSupport = NullConditionalRewriteSupport.Rewrite)]
    public static Book ToBook(this book a) => new Book
    {
        id = a.id,
        qty = a.qty,
        name = a.name,
        year = a.year,
        isbn = a.isbn,
        issn = a.issn,
        ean = a.ean,
        author = a.author,
        website = a.website,
        
        location = a.location,
        fixture = a.fixture,
        page_count = a.page_count,
        
        photocopy = a.photocopy,
        loan = a.loan,
        vip = a.vip,

        barcode = a.barcode?.ToBarcode(),
        category = a.category?.ToCategory(),
        publisher = a.publisher?.ToPublisher(),
        book_language = a.book_language.ToBookLanguage(),

        active_borrow_count = a.borrows.Count(b => b.end == null)
    };
}