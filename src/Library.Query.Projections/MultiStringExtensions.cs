using EntityFrameworkCore.Projectables;
using Library.Models;
using Library.Storage;

namespace Library.Query.Projections;

public static class MultiStringExtensions
{
    [Projectable]
    public static MultiString ToMultiString(this multi_string ms) => new MultiString
    {
        en = ms.en,
        tr = ms.tr
    };
    
    public static multi_string ToMultiString(this MultiString ms)
    {
        return new multi_string
        {
            en = ms.en,
            tr = ms.tr
        };
    }
    
    public static string GetLanguageString(this multi_string ms, string code)
    {
        return code switch
        {
            "en" => ms.en,
            "tr" => ms.tr ?? ms.en,
            _ => ms.en
        };
    }
    
    public static string GetLanguageString(this MultiString ms, string code)
    {
        return code switch
        {
            "en" => ms.en,
            "tr" => ms.tr ?? ms.en,
            _ => ms.en
        };
    }
}