using CodeGenApi.Common.Dto;
using CodeGenApi.Business.Model;
using CodeGenApi.Business.Interfaces;
using CodeGenApi.Business.Helper;

namespace CodeGenApi.Business.Concrete;

/// <summary>
/// Her varlık için GET, GET/{id}, POST, PUT/{id} ve DELETE/{id} uç noktalarını içeren controller üretir.
/// </summary>
public class ControllerGenerator : IControllerGenerator
{
    public GeneratedFile Generate(GenerationModel model, EntityModel entity)
    {
        var name = entity.Name;
        var set = $"_context.{entity.PluralName}";
        var w = new CodeWriter();

        w.Line("using Microsoft.AspNetCore.Mvc;")
         .Line("using Microsoft.EntityFrameworkCore;")
         .Line($"using {model.Namespace}.Data;")
         .Line($"using {model.Namespace}.Entities;")
         .Line()
         .Line($"namespace {model.Namespace}.Controllers;")
         .Line()
         .Line("[ApiController]")
         .Line("[Route(\"api/[controller]\")]")
         .Line($"public class {name}Controller : ControllerBase")
         .OpenBlock()
         .Line("private readonly AppDbContext _context;")
         .Line()
         .Line($"public {name}Controller(AppDbContext context)")
         .OpenBlock()
         .Line("_context = context;")
         .CloseBlock();

        // GET api/Product
        w.Line()
         .Line("[HttpGet]")
         .Line($"public async Task<ActionResult<List<{name}>>> GetAll()")
         .OpenBlock()
         .Line($"return await {set}.AsNoTracking().ToListAsync();")
         .CloseBlock();

        // GET api/Product/5
        w.Line()
         .Line("[HttpGet(\"{id}\")]")
         .Line($"public async Task<ActionResult<{name}>> GetById(int id)")
         .OpenBlock()
         .Line($"var item = await {set}.FindAsync(id);")
         .Line()
         .Line("if (item is null)")
         .OpenBlock()
         .Line("return NotFound();")
         .CloseBlock()
         .Line()
         .Line("return item;")
         .CloseBlock();

        // POST api/Product
        w.Line()
         .Line("[HttpPost]")
         .Line($"public async Task<ActionResult<{name}>> Create({name} item)")
         .OpenBlock()
         .Line("item.Id = 0;");
        WriteDetachNavigations(w, entity);
        w.Line($"{set}.Add(item);")
         .Line();
        WriteSave(w);
        w.Line()
         .Line("return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);")
         .CloseBlock();

        // PUT api/Product/5
        w.Line()
         .Line("[HttpPut(\"{id}\")]")
         .Line($"public async Task<IActionResult> Update(int id, {name} item)")
         .OpenBlock()
         .Line("if (id != item.Id)")
         .OpenBlock()
         .Line("return BadRequest(\"The id in the URL does not match the id in the body.\");")
         .CloseBlock()
         .Line()
         .Line($"if (!await {set}.AnyAsync(e => e.Id == id))")
         .OpenBlock()
         .Line("return NotFound();")
         .CloseBlock()
         .Line();
        WriteDetachNavigations(w, entity);
        w.Line($"{set}.Update(item);")
         .Line();
        WriteSave(w);
        w.Line()
         .Line("return NoContent();")
         .CloseBlock();

        // DELETE api/Product/5
        w.Line()
         .Line("[HttpDelete(\"{id}\")]")
         .Line("public async Task<IActionResult> Delete(int id)")
         .OpenBlock()
         .Line($"var item = await {set}.FindAsync(id);")
         .Line()
         .Line("if (item is null)")
         .OpenBlock()
         .Line("return NotFound();")
         .CloseBlock()
         .Line()
         .Line($"{set}.Remove(item);")
         .Line();
        WriteSave(w);
        w.Line()
         .Line("return NoContent();")
         .CloseBlock();

        w.CloseBlock();

        return new GeneratedFile($"Controllers/{name}Controller.cs", w.ToString());
    }

    /// <summary>
    /// İstek gövdesinde gelen ilişkili nesneler yok sayılır; ilişki yalnızca yabancı anahtar (örn. CategoryId) ile kurulur.
    /// </summary>
    private static void WriteDetachNavigations(CodeWriter w, EntityModel entity)
    {
        foreach (var foreignKey in entity.ForeignKeys)
        {
            w.Line($"item.{foreignKey.PrincipalEntityName} = null;");
        }

        foreach (var collection in entity.Collections)
        {
            w.Line($"item.{collection.DependentPluralName}.Clear();");
        }

        foreach (var reference in entity.References)
        {
            w.Line($"item.{reference.DependentEntityName} = null;");
        }

        foreach (var navigation in entity.ManyToManyNavigations)
        {
            w.Line($"item.{navigation.PropertyName}.Clear();");
        }
    }

    private static void WriteSave(CodeWriter w)
    {
        w.Line("try")
         .OpenBlock()
         .Line("await _context.SaveChangesAsync();")
         .CloseBlock()
         .Line("catch (DbUpdateException ex)")
         .OpenBlock()
         .Line("return BadRequest(ex.InnerException?.Message ?? ex.Message);")
         .CloseBlock();
    }
}
