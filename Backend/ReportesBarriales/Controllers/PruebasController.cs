using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportesBarriales.Dominio;

[Route("api/[controller]")]
[ApiController]
public class PruebasController : ControllerBase
{
    private readonly ReportesBarrialesContext _context;
    public PruebasController(ReportesBarrialesContext context)
    {
        _context = context;
    }

    // GET: api/Prueba
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Prueba>>> GetPrueba()
    {
        return await _context.Prueba.ToListAsync();
    }

    // GET: api/Prueba/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Prueba>> GetPrueba(int id)
    {
        var prueba = await _context.Prueba.FindAsync(id);

        if (prueba == null)
        {
            return NotFound();
        }

        return prueba;
    }

    // PUT: api/Prueba/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutPrueba(int? id, Prueba prueba)
    {
        if (id != prueba.Id)
        {
            return BadRequest();
        }

        _context.Entry(prueba).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PruebaExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Prueba
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Prueba>> PostPrueba(Prueba prueba)
    {
        _context.Prueba.Add(prueba);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetPrueba", new { id = prueba.Id }, prueba);
    }

    // DELETE: api/Prueba/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePrueba(int? id)
    {
        var prueba = await _context.Prueba.FindAsync(id);
        if (prueba == null)
        {
            return NotFound();
        }

        _context.Prueba.Remove(prueba);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool PruebaExists(int? id)
    {
        return _context.Prueba.Any(e => e.Id == id);
    }
}
