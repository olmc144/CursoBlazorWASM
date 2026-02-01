using Microsoft.AspNetCore.Mvc;
using MiBlazorMudApp.AccessData.Data;
using MiBlazorMudApp.Shared.Entities;
using Microsoft.EntityFrameworkCore;

namespace MiBlazorMudApp.Backend.Controllers;

[Route("api/cities")]
[ApiController]
public class CitiesController : ControllerBase
{
    private readonly DataContext _context;

    public CitiesController(DataContext dataContext)
    {
        _context = dataContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<City>>> GetCities()
    {
        try
        {
            var listCity = await _context.Cities.OrderBy(x => x.Name).ToListAsync();

            return Ok(listCity);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("id")]
    public async Task<ActionResult<City>> GetCity(int id)
    {
        var state = await _context.Cities.FindAsync(id);
        
        return Ok(state);
    }

    [HttpPost]
    public async Task<IActionResult> PostCity([FromBody] City modelo)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _context.Cities.Add(modelo);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction(nameof(GetCity), new { id = modelo.CityId }, modelo);
        }
        catch (DbUpdateException dbEx)
        {
            if (dbEx.InnerException?.Message.Contains("unique constraint") == true || 
                dbEx.InnerException?.Message.Contains("duplicate key") == true)
            {
                return Conflict(new { error = "Conflict", message = $"La ciudad '{modelo.Name}' ya existe en la base de datos." });
            }
            
            return StatusCode(500, "Error interno al guardar el registro.");
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<City>> PutCity(int id, City model)
    {
        if (id != model.CityId)
        {
            return BadRequest("Discrepancia en la identificación: la identificación de la ruta debe coincidir con el StateId del cuerpo de la solicitud.");
        }
        
        var updateModel = await _context.Cities.FirstOrDefaultAsync(c => c.CityId == id);
        
        if (updateModel == null)
        {
            return NotFound(); // Return 404 if the country does not exist
        }
        
        updateModel.Name = model.Name;
        
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Handle concurrency issues if necessary (e.g., entity was deleted by another user)
            return Conflict(); 
        }
        
        return Ok(model);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteCity(int id)
    {
        try
        {
            var modelRemove = await _context.Cities.FindAsync(id);

            if (modelRemove == null)
            {
                return BadRequest("No se encontró el registro para eliminarlo");
            }

            _context.Cities.Remove(modelRemove);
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