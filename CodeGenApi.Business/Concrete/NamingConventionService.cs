using System.Text;
using CodeGenApi.Business.Interfaces;

namespace CodeGenApi.Business.Concrete;

public class NamingConventionService : INamingConventionService
{
    private static readonly Dictionary<char, char> TurkishToAscii = new()
    {
        ['ç'] = 'c', ['Ç'] = 'C', ['ğ'] = 'g', ['Ğ'] = 'G', ['ı'] = 'i', ['İ'] = 'I',
        ['ö'] = 'o', ['Ö'] = 'O', ['ş'] = 's', ['Ş'] = 'S', ['ü'] = 'u', ['Ü'] = 'U'
    };

    public string Pluralize(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return name;
        }

        var lower = name.ToLowerInvariant();

        if (lower.EndsWith('y') && lower.Length > 1 && !"aeiou".Contains(lower[^2]))
        {
            return name[..^1] + "ies";
        }

        if (lower.EndsWith('s') || lower.EndsWith('x') || lower.EndsWith('z') ||
            lower.EndsWith("ch") || lower.EndsWith("sh"))
        {
            return name + "es";
        }

        return name + "s";
    }

    public string ToPascalCase(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return name;
        }

        return char.ToUpperInvariant(name[0]) + name[1..];
    }

    public string ToNamespace(string projectName)
    {
        var builder = new StringBuilder();

        foreach (var word in SplitWords(projectName))
        {
            builder.Append(char.ToUpperInvariant(word[0]));
            builder.Append(word[1..]);
        }

        var result = builder.ToString();

        if (result.Length == 0)
        {
            return "GeneratedApp";
        }

        return char.IsDigit(result[0]) ? "App" + result : result;
    }

    public string ToDatabaseName(string projectName)
    {
        var words = SplitWords(projectName).Select(w => w.ToLowerInvariant()).ToList();

        return words.Count == 0 ? "app_db" : string.Join("_", words) + "_db";
    }

    public string ToForeignKeyName(string principalEntityName) => principalEntityName + "Id";

    /// <summary>Türkçe karakterleri ASCII'ye çevirir ve harf/rakam dışındaki karakterlerden böler.</summary>
    private static IEnumerable<string> SplitWords(string text)
    {
        var current = new StringBuilder();

        foreach (var original in text)
        {
            var c = TurkishToAscii.TryGetValue(original, out var ascii) ? ascii : original;

            if (char.IsAsciiLetterOrDigit(c))
            {
                current.Append(c);
            }
            else if (current.Length > 0)
            {
                yield return current.ToString();
                current.Clear();
            }
        }

        if (current.Length > 0)
        {
            yield return current.ToString();
        }
    }
}
