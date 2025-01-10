
using EntityFrameworkCore.Projectables;
using Library.Models;
using Library.Storage;

namespace Library.Query.Projections;

public static class BookLanguageExtensions
{    
    [Projectable]
    public static BookLanguage ToBookLanguage(this book_language a) => new BookLanguage
    {
        id = a.id,
        priority = a.priority,
        name = a.name.ToMultiString(),
        created_at = a.created_at,
        updated_at = a.updated_at,
    };
}
