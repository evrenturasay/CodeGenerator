using CodeGenApi.DataAccess.Interfaces;
using CodeGenApi.Common.Model;
using CodeGenApi.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeGenApi.DataAccess.Concrete;

public class RelationDefinitionRepository : IRelationDefinitionRepository
{
    private readonly CodeGenContext _context;

    public RelationDefinitionRepository(CodeGenContext context)
    {
        _context = context;
    }

    public Task<List<RELATION_DEFINITION>> GetByProjectIdAsync(int projectId)
    {
        return WithEntities()
            .Where(r => r.PROJECTID == projectId)
            .OrderBy(r => r.ID)
            .ToListAsync();
    }

    public Task<List<RELATION_DEFINITION>> GetByDependentEntityIdAsync(int dependentEntityId)
    {
        return WithEntities()
            .Where(r => r.DEPENDENTENTITYID == dependentEntityId)
            .ToListAsync();
    }

    public Task<List<RELATION_DEFINITION>> GetByPrincipalEntityIdAsync(int principalEntityId)
    {
        return WithEntities()
            .Where(r => r.PRINCIPALENTITYID == principalEntityId)
            .ToListAsync();
    }

    public Task<RELATION_DEFINITION?> GetByIdAsync(int id)
    {
        return _context.RELATION_DEFINITION.FirstOrDefaultAsync(r => r.ID == id);
    }

    public Task<List<RELATION_DEFINITION>> GetBetweenAsync(int firstEntityId, int secondEntityId)
    {
        return WithEntities()
            .Where(r => (r.PRINCIPALENTITYID == firstEntityId && r.DEPENDENTENTITYID == secondEntityId) ||
                        (r.PRINCIPALENTITYID == secondEntityId && r.DEPENDENTENTITYID == firstEntityId))
            .ToListAsync();
    }

    public async Task AddAsync(RELATION_DEFINITION relation)
    {
        _context.RELATION_DEFINITION.Add(relation);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(RELATION_DEFINITION relation)
    {
        _context.RELATION_DEFINITION.Remove(relation);
        await _context.SaveChangesAsync();
    }

    private IQueryable<RELATION_DEFINITION> WithEntities()
    {
        return _context.RELATION_DEFINITION
            .Include(r => r.PRINCIPALENTITY)
            .Include(r => r.DEPENDENTENTITY);
    }
}
