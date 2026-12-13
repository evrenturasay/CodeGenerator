namespace CodeGenApi.Common.Exceptions;

/// <summary>
/// Gelen veri bir iş kuralını ihlal ettiğinde fırlatılır (HTTP 400).
/// </summary>
public class BusinessValidationException : Exception
{
    public BusinessValidationException(string message) : base(message)
    {
    }
}
