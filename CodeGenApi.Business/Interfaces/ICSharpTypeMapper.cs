using CodeGenApi.Business.Model;

namespace CodeGenApi.Business.Interfaces;

/// <summary>Bir alanın C# tipini belirler (örn. "decimal", "string?").</summary>
public interface ICSharpTypeMapper
{
    string Map(PropertyModel property);
}
