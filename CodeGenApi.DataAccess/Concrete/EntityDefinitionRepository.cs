using CodeGenApi.DataAccess.Interfaces;
using CodeGenApi.Common.Model;
using CodeGenApi.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeGenApi.DataAccess.Concrete;

public class EntityDefinitionRepository : IEntityDefinitionRepository
{
    private readonly CodeGenContext _context;

    public EntityDefinitionRepository(CodeGenContext context)
    {
        _context = context;
    }

    public Task<List<ENTITY_DEFINITION>> GetByProjectIdAsync(int projectId)
    {
        return _context.ENTITY_DEFINITION
            .Include(e => e.PROPERTIES)
            .Where(e => e.PROJECTID == projectId)
            .OrderBy(e => e.ID)
            .ToListAsync();
    }

    public Task<ENTITY_DEFINITION?> GetByIdAsync(int id)
    {
        return _context.ENTITY_DEFINITION
            .Include(e => e.PROPERTIES)
            .FirstOrDefaultAsync(e => e.ID == id);
    }

    public Task<bool> NameExistsAsync(int projectId, string name, int? excludeId = null)
    {
        var lowerName = name.ToLower();
        return _context.ENTITY_DEFINITION.AnyAsync(e =>
            e.PROJECTID == projectId &&
            e.NAME.ToLower() == lowerName &&
            (excludeId == null || e.ID != excludeId));
    }

    public async Task AddAsync(ENTITY_DEFINITION entity)
    {
        _context.ENTITY_DEFINITION.Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ENTITY_DEFINITION entity)
    {
        _context.ENTITY_DEFINITION.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(ENTITY_DEFINITION entity)
    {
        _context.ENTITY_DEFINITION.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
