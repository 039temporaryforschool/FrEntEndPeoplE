using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FrontEndPeople.Data;
using FrontEndPeople.Models;

namespace FrontEndPeople.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PeoplesController : ControllerBase
{
    private readonly AppDbContext _context;

    public PeoplesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<People>>> GetPeople()
    {
        return await _context.Peoples.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<People>> GetPeople(int id)
    {
        var people = await _context.Peoples.FindAsync(id);

        if (people == null)
            return NotFound();

        return people;
    }

    [HttpPost]
    public async Task<ActionResult<People>> CreatePeople(People people)
    {
        _context.Peoples.Add(people);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPeople), new { id = people.Id }, people);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePeople(int id, People people)
    {
        if (id != people.Id)
            return BadRequest();

        _context.Entry(people).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePeople(int id)
    {
        var people = await _context.Peoples.FindAsync(id);
        if (people == null)
            return NotFound();

        _context.Peoples.Remove(people);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
