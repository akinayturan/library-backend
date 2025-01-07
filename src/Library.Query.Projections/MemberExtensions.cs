
using EntityFrameworkCore.Projectables;
using Library.Models;
using Library.Storage;

namespace Library.Query.Projections;

public static class MemberExtensions
{    
    [Projectable]
    public static Member ToMember(this member a) => new Member
    {
        id = a.id,
        name = a.name,
        address = a.address,
        email = a.email,
        phone = a.phone,
        created_at = a.created_at,
        updated_at = a.updated_at,
        active_borrow_count = a.borrows.Count(b => b.end == null)
    };
}
