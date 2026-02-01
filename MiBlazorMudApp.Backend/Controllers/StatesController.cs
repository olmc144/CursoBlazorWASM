using Microsoft.AspNetCore.Mvc;
using MiBlazorMudApp.AccessData.Data;
using MiBlazorMudApp.Shared.Entities;
using Microsoft.EntityFrameworkCore;

namespace MiBlazorMudApp.Backend.Controllers;

[Route("api/states")]
[ApiController]
public class StatesController : ControllerBase
{
    private readonly DataContext _context;

    public StatesController(DataContext dataContext)
    {
        _context = dataContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Country>>> GetStates()
    {
        try
        {
            var listState = await _context.States.Include(s => s.Cities).OrderBy(x => x.Name).ToListAsync();

            return Ok(listState);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("id")]
    public async Task<ActionResult<Country>> GetState(int id)
    {
        var state = await _context.States.FindAsync(id);
        
        return Ok(state);
    }

    [HttpPost]
    public async Task<IActionResult> PostState([FromBody] State modelo)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _context.States.Add(modelo);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction(nameof(GetState), new { id = modelo.StateId }, modelo);
        }
        catch (DbUpdateException dbEx)
        {
            if (dbEx.InnerException?.Message.Contains("unique constraint") == true || 
                dbEx.InnerException?.Message.Contains("duplicate key") == true)
            {
                return Conflict(new { error = "Conflict", message = $"El estado '{modelo.Name}' ya existe en la base de datos." });
            }
            
            return StatusCode(500, "Error interno al guardar el registro.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    //[HttpPut("{id:int}")]
    [HttpPut]
    public async Task<ActionResult<State>> PutState(State model)
    {
        try
        {
            var updateModel = await _context.States.FirstOrDefaultAsync(x => x.StateId == model.StateId);
            updateModel!.Name = model.Name;
            updateModel.CountryId = model.CountryId;

            _context.States.Update(updateModel);
            await _context.SaveChangesAsync();

            return Ok(updateModel);
        }
        catch (DbUpdateException dbEx)
        {
            if (dbEx.InnerException?.Message.Contains("unique constraint") == true || 
                dbEx.InnerException?.Message.Contains("duplicate key") == true)
            {
                return Conflict(new { error = "Conflict", message = $"El estado '{model.Name}' ya existe en la base de datos." });
            }
            
            return BadRequest(dbEx.InnerException?.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteState(int id)
    {
        try
        {
            var modelRemove = await _context.States.FindAsync(id);

            if (modelRemove == null)
            {
                return BadRequest("No se encontró el registro para eliminarlo");
            }

            _context.States.Remove(modelRemove);
            await _context.SaveChangesAsync();

            return Ok();
        }
        catch (DbUpdateException dbEx)
        {
            if (dbEx.InnerException!.Message.Contains("REFERENCE"))
            {
                return BadRequest("No se puede eliminar el país porque tiene registros relacionados.");
            }

            return BadRequest(dbEx.InnerException.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}