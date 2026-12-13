using CodeGenApi.Common.Model;

namespace CodeGenApi.DataAccess.Interfaces;

/// <summary>
/// Proje kayıtlarına erişim. Yalnızca projeler için gereken işlemleri içerir.
/// </summary>
public interface IProjectRepository
{
    /// <summary>Tüm projeleri varlıkları, alanları ve ilişkileriyle birlikte getirir (proje istatistikleri için).</summary>
    Task<List<PROJECT>> GetAllAsync();

    Task<PROJECT?> GetByIdAsync(int id);

    /// <summary>Projeyi varlıkları, alanları ve ilişkileriyle birlikte getirir (kod üretimi ve proje istatistikleri için).</summary>
    Task<PROJECT?> GetWithDetailsAsync(int id);

    Task<bool> NameExistsAsync(string name, int? excludeId = null);

    Task AddAsync(PROJECT project);

    Task UpdateAsync(PROJECT project);

    Task DeleteAsync(PROJECT project);
}
