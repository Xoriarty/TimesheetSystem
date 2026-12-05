using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TimesheetSystem.Api.Models;

[Route("api/[controller]")]
[ApiController]
public class AbsenceRequestsController : ControllerBase
{
    private readonly AppDbContext _context;
    public AbsenceRequestsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/AbsenceRequest
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AbsenceRequest>>> GetAbsenceRequest()
    {
        return await _context.AbsenceRequests.ToListAsync();
    }

    // GET: api/AbsenceRequest/5
    [HttpGet("{id}")]
    public async Task<ActionResult<AbsenceRequest>> GetAbsenceRequest(int id)
    {
        var absencerequest = await _context.AbsenceRequests.FindAsync(id);

        if (absencerequest == null)
        {
            return NotFound();
        }

        return absencerequest;
    }

    // PUT: api/AbsenceRequest/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutAbsenceRequest(int? id, AbsenceRequest absencerequest)
    {
        if (id != absencerequest.Id)
        {
            return BadRequest();
        }

        _context.Entry(absencerequest).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!AbsenceRequestExists(id))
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

    // POST: api/AbsenceRequest
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<AbsenceRequest>> PostAbsenceRequest(AbsenceRequest absencerequest)
    {
        _context.AbsenceRequests.Add(absencerequest);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetAbsenceRequest", new { id = absencerequest.Id }, absencerequest);
    }

    // DELETE: api/AbsenceRequest/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAbsenceRequest(int? id)
    {
        var absencerequest = await _context.AbsenceRequests.FindAsync(id);
        if (absencerequest == null)
        {
            return NotFound();
        }

        _context.AbsenceRequests.Remove(absencerequest);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool AbsenceRequestExists(int? id)
    {
        return _context.AbsenceRequests.Any(e => e.Id == id);
    }
}
