using System.Text.RegularExpressions;
using CodeGenApi.Common.Exceptions;
using CodeGenApi.Business.Interfaces;

namespace CodeGenApi.Business.Concrete;

public partial class IdentifierValidator : IIdentifierValidator
{
    private const int MaxLength = 60;

    public void EnsureValid(string name, string label)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessValidationException($"{label} is required.");
        }

        if (name.Length > MaxLength)
        {
            throw new BusinessValidationException($"{label} can be at most {MaxLength} characters.");
        }

        if (!IdentifierRegex().IsMatch(name))
        {
            throw new BusinessValidationException(
                $"{label} must start with an English letter and contain only English letters, digits or '_'.");
        }
    }

    [GeneratedRegex("^[A-Za-z][A-Za-z0-9_]*$")]
    private static partial Regex IdentifierRegex();
}
