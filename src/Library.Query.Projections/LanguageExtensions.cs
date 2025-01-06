
using EntityFrameworkCore.Projectables;
using Library.Models;
using Library.Storage;

namespace Library.Query.Projections;

public static class LanguageExtensions
{
    [Projectable(NullConditionalRewriteSupport = NullConditionalRewriteSupport.Rewrite)]
    public static Language ToLanguage(this language a) => new Language
    {
        id = a.id,
        enabled = a.enabled,
        priority = a.priority,
        name = a.name,
        language_code = a.language_code,
        language_name = a.language_name,
        icon = a.icon.ToFile(),
        parent = a.parent?.ToLanguageWoParent(),
        precompiled_json = a.precompiled_json.ToFile(),
        created_at = a.created_at,
        updated_at = a.updated_at
    };
    
    [Projectable(NullConditionalRewriteSupport = NullConditionalRewriteSupport.Rewrite)]
    public static Language ToLanguageWoParent(this language a) => new Language
    {
        id = a.id,
        enabled = a.enabled,
        priority = a.priority,
        name = a.name,
        language_code = a.language_code,
        language_name = a.language_name,
        icon = a.icon.ToFile(),
        precompiled_json = a.precompiled_json.ToFile(),
        created_at = a.created_at,
        updated_at = a.updated_at
    };
}