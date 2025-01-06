using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace Library.Storage.Services;

public class LanguageService
{
    private readonly AppDbContext db;
    private readonly FileService fs;

    public LanguageService(AppDbContext db, FileService fs)
    {
        this.db = db;
        this.fs = fs;
    }

    public async Task UpdateLanguageJson(int id)
    {
        var languages = await db.GetDependentLanguages(id)
            .Include(a => a.parent)
            .ThenInclude(a => a.precompiled_json)
            .Include(a => a.values)
            .ToListAsync();

        Dictionary<string, string> values;

        if (languages.First().parent != null)
        {
            var file = languages.First().parent.precompiled_json;
            if (file == null)
            {
                await UpdateLanguageJson(languages.First().parent.id);
                return;
            }
            else
            {
                await using var stream = await fs.OpenRead(file);
                values = await JsonSerializer.DeserializeAsync<Dictionary<string, string>>(stream);
            }
        }
        else
        {
            values = new Dictionary<string, string>();
        }

        foreach (var language in languages)
        {
            ApplyKeys(language.values, values);

            using var ms = new MemoryStream();
            await JsonSerializer.SerializeAsync(ms, values);
            ms.Seek(0, SeekOrigin.Begin);

            var file = await fs.upload(ms, language.language_code + ".json", ms.Length,
                "application/json; charset=utf-8");
            language.precompiled_json_id = file.id;
        }

        await db.SaveChangesAsync();
    }

    private static bool ApplyKeys(List<language_value> values, Dictionary<string, string> _values)
    {
        bool ret = false;
        foreach (var value in values)
        {
            if (!_values.TryGetValue(value.key, out var prevValue) || prevValue != value.value)
            {
                ret = true;
            }

            _values[value.key] = value.value;
        }

        return ret;
    }
}