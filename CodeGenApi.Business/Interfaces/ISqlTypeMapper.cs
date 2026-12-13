using CodeGenApi.Business.Model;

namespace CodeGenApi.Business.Interfaces;

/// <summary>Bir alanın PostgreSQL kolon tipini belirler (örn. "numeric", "character varying(100)").</summary>
public interface ISqlTypeMapper
{
    string Map(PropertyModel property);
}
