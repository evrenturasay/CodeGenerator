namespace CodeGenApi.Common.Exceptions;

/// <summary>
/// Aynı isimde kayıt zaten varsa fırlatılır (HTTP 409).
/// </summary>
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}
