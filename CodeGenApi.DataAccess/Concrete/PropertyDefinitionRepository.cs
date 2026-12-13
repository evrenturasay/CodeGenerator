using CodeGenApi.DataAccess.Interfaces;
using CodeGenApi.Common.Model;
using CodeGenApi.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeGenApi.DataAccess.Concrete;

public class PropertyDefinitionRepository : IPropertyDefinitionRepository
{
    private readonly CodeGenContext _context;

    public PropertyDefinitionRepository(CodeGenContext context)
    {
        _context = context;
    }

    public Task<List<PROPERTY_DEFINITION>> GetByEntityIdAsync(int entityDefinitionId)
    {
        return _context.PROPERTY_DEFINITION
            .Where(p => p.ENTITYDEFINITIONID == entityDefinitionId)
            .OrderBy(p => p.ID)
            .ToListAsync();
    }

    public Task<PROPERTY_DEFINITION?> GetByIdAsync(int id)
    {
        return _context.PROPERTY_DEFINITION.FirstOrDefaultAsync(p => p.ID == id);
    }

    public Task<bool> NameExistsAsync(int entityDefinitionId, string name, int? excludeId = null)
    {
        var lowerName = name.ToLower();
        return _context.PROPERTY_DEFINITION.AnyAsync(p =>
            p.ENTITYDEFINITIONID == entityDefinitionId &&
            p.NAME.ToLower() == lowerName &&
            (excludeId == null || p.ID != excludeId));
    }

    public async Task AddAsync(PROPERTY_DEFINITION property)
    {
        _context.PROPERTY_DEFINITION.Add(property);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(PROPERTY_DEFINITION property)
    {
        _context.PROPERTY_DEFINITION.Update(property);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(PROPERTY_DEFINITION property)
    {
        _context.PROPERTY_DEFINITION.Remove(property);
        await _context.SaveChangesAsync();
    }
}
