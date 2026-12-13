namespace CodeGenApi.Business.Interfaces;

/// <summary>
/// Varlık ve alan adlarının geçerli bir C# tanımlayıcısı olup olmadığını denetler.
/// </summary>
public interface IIdentifierValidator
{
    /// <summary>Ad geçersizse BusinessValidationException fırlatır.</summary>
    /// <param name="name">Denetlenecek ad.</param>
    /// <param name="label">Hata mesajında kullanılacak alan etiketi (örn. "Entity name").</param>
    void EnsureValid(string name, string label);
}
