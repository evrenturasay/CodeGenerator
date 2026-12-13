namespace CodeGenApi.Common.Exceptions;

/// <summary>
/// İstenen kayıt bulunamadığında fırlatılır (HTTP 404).
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}
