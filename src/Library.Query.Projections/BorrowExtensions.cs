using EntityFrameworkCore.Projectables;
using Library.Models;
using Library.Storage;

namespace Library.Query.Projections;

public static class BorrowExtensions
{
    [Projectable(NullConditionalRewriteSupport = NullConditionalRewriteSupport.Rewrite)]
    public static Borrow ToBorrow(this borrow a) => new Borrow
    {
        id = a.id,
        start = a.start,
        end = a.end,
        member = a.member?.ToMember(),
        book = a.book?.ToBook(),
        created_at = a.created_at,
        updated_at = a.updated_at,
    };
}
