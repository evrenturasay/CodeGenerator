using System.Text;

namespace CodeGenApi.Business.Helper;

/// <summary>
/// Girintiyi kendisi takip eden küçük bir metin yazıcı. Üreticilerin kodu okunur biçimde yazmasını sağlar.
/// </summary>
public class CodeWriter
{
    private const string IndentUnit = "    ";

    private readonly StringBuilder _builder = new();
    private int _indent;

    public CodeWriter Line(string text = "")
    {
        if (text.Length == 0)
        {
            _builder.AppendLine();
        }
        else
        {
            _builder.Append(string.Concat(Enumerable.Repeat(IndentUnit, _indent))).AppendLine(text);
        }

        return this;
    }

    /// <summary>"{" yazar ve girintiyi bir seviye artırır.</summary>
    public CodeWriter OpenBlock()
    {
        Line("{");
        _indent++;
        return this;
    }

    /// <summary>Girintiyi bir seviye azaltır ve "}" (veya verilen kapanışı) yazar.</summary>
    public CodeWriter CloseBlock(string closing = "}")
    {
        _indent--;
        Line(closing);
        return this;
    }

    public CodeWriter Indent()
    {
        _indent++;
        return this;
    }

    public CodeWriter Unindent()
    {
        _indent--;
        return this;
    }

    public override string ToString() => _builder.ToString();
}
