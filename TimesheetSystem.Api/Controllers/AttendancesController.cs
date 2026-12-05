using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TimesheetSystem.Api.Models;

[Route("api/[controller]")]
[ApiController]
public class AttendancesController : ControllerBase
{
    private readonly AppDbContext _context;
    public AttendancesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Attendance
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Attendance>>> GetAttendance()
    {
        return await _context.Attendances.ToListAsync();
    }

    // GET: api/Attendance/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Attendance>> GetAttendance(int id)
    {
        var attendance = await _context.Attendances.FindAsync(id);

        if (attendance == null)
        {
            return NotFound();
        }

        return attendance;
    }
    // GET: api/Attendances/by-employee/1?month=12&year=2026
    [HttpGet("by-employee/{employeeId}")]
    public async Task<ActionResult<IEnumerable<Attendance>>> GetAttendancesByEmployee(int employeeId, [FromQuery] int month, [FromQuery] int year)
    {
        var attendances = await _context.Attendances
            .Where(a => a.EmployeeId == employeeId && a.Date.Month == month && a.Date.Year == year)
            .OrderBy(a => a.Date)
            .ToListAsync();

        return attendances;
    }

    // PUT: api/Attendance/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutAttendance(int? id, Attendance attendance)
    {
        if (id != attendance.Id)
        {
            return BadRequest();
        }

        _context.Entry(attendance).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!AttendanceExists(id))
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

    // POST: api/Attendance
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Attendance>> PostAttendance(Attendance attendance)
    {
        _context.Attendances.Add(attendance);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetAttendance", new { id = attendance.Id }, attendance);
    }

    // DELETE: api/Attendance/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAttendance(int? id)
    {
        var attendance = await _context.Attendances.FindAsync(id);
        if (attendance == null)
        {
            return NotFound();
        }

        _context.Attendances.Remove(attendance);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool AttendanceExists(int? id)
    {
        return _context.Attendances.Any(e => e.Id == id);
    }
}
