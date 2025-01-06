
using EntityFrameworkCore.Projectables;
using Library.Models;
using Library.Storage;

namespace Library.Query.Projections;

public static class UserExtensions
{    
    [Projectable(NullConditionalRewriteSupport = NullConditionalRewriteSupport.Rewrite)]
    public static User ToUser(this user a) => new User
    {
        id = a.id,
        first_name = a.first_name,
        last_name = a.last_name,
        email = a.email,
        type = a.type,
        created_at = a.created_at,
        is_password_present = a.password != null,
        password_updated_at = a.password_set_at
    };
}
