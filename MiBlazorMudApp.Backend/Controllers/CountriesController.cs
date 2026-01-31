using MiBlazorMudApp.AccessData.Data;
using MiBlazorMudApp.Shared.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MiBlazorMudApp.Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CountriesController : ControllerBase
{
    private readonly DataContext _context;
    
    public CountriesController(DataContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Country>>> GetCountries()
    {
        try
        {
            var countries = await _context.Countries
                .Include(s => s.States)
                !.ThenInclude(c => c.Cities)
                .OrderBy(s => s.Name).ToListAsync();

            return Ok(countries);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpGet("id")]
    public async Task<ActionResult<Country>> GetCountry(int id)
    {
        var country = await _context.Countries.FindAsync(id);
        
        return Ok(country);
    }

    [HttpPost]
    public async Task<IActionResult> PostCountry([FromBody] Country modelo)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            _context.Countries.Add(modelo);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction(nameof(GetCountry), new { id = modelo.CountryId }, modelo);
        }
        catch (DbUpdateException dbEx)
        {
            if (dbEx.InnerException?.Message.Contains("unique constraint") == true || 
                dbEx.InnerException?.Message.Contains("duplicate key") == true)
            {
                return Conflict(new { error = "Conflict", message = $"El país '{modelo.Name}' ya existe en la base de datos." });
            }
            
            return StatusCode(500, "Error interno al guardar el registro.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Country>> PutCountry(int id, Country country)
    {
        if (id != country.CountryId)
        {
            return BadRequest("Discrepancia en la identificación: la identificación de la ruta debe coincidir con el CountryId del cuerpo de la solicitud.");
        }
        
        var updateCountry = await _context.Countries.FirstOrDefaultAsync(c => c.CountryId == id);
        
        if (updateCountry == null)
        {
            return NotFound(); // Return 404 if the country does not exist
        }
        
        updateCountry.Name = country.Name;
        updateCountry.Code = country.Code;
        
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Handle concurrency issues if necessary (e.g., entity was deleted by another user)
            return Conflict(); 
        }
        
        return Ok(country);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteCountry(int id)
    {
        try
        {
            var countryToDelete = await _context.Countries.FindAsync(id);

            if (countryToDelete == null)
            {
                return BadRequest("No se encontró el registro para eliminarlo");
            }

            _context.Countries.Remove(countryToDelete);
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