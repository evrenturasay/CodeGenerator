using CodeGenApi.DataAccess.Interfaces;
using CodeGenApi.Common.Model;
using CodeGenApi.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeGenApi.DataAccess.Concrete;

public class ProjectRepository : IProjectRepository
{
    private readonly CodeGenContext _context;

    public ProjectRepository(CodeGenContext context)
    {
        _context = context;
    }

    public Task<List<PROJECT>> GetAllAsync()
    {
        // Proje kartlarındaki istatistikler (alan, ilişki sayısı) için varlıklar, alanlar ve ilişkiler de yüklenir.
        return _context.PROJECT
            .Include(p => p.ENTITIES).ThenInclude(e => e.PROPERTIES)
            .Include(p => p.RELATIONS)
            .OrderBy(p => p.NAME)
            .AsSplitQuery()
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<PROJECT?> GetByIdAsync(int id)
    {
        return _context.PROJECT
            .Include(p => p.ENTITIES)
            .FirstOrDefaultAsync(p => p.ID == id);
    }

    public Task<PROJECT?> GetWithDetailsAsync(int id)
    {
        return _context.PROJECT
            .Include(p => p.ENTITIES).ThenInclude(e => e.PROPERTIES)
            .Include(p => p.RELATIONS).ThenInclude(r => r.PRINCIPALENTITY)
            .Include(p => p.RELATIONS).ThenInclude(r => r.DEPENDENTENTITY)
            .AsSplitQuery()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ID == id);
    }

    public Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        var lowerName = name.ToLower();
        return _context.PROJECT.AnyAsync(p => p.NAME.ToLower() == lowerName && (excludeId == null || p.ID != excludeId));
    }

    public async Task AddAsync(PROJECT project)
    {
        _context.PROJECT.Add(project);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(PROJECT project)
    {
        _context.PROJECT.Update(project);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(PROJECT project)
    {
        _context.PROJECT.Remove(project);
        await _context.SaveChangesAsync();
    }
}
