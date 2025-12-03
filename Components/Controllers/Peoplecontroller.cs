using Microsoft.AspNetCore.Mvc;
using FrontEndPeople.Models;

[ApiController]
[Route("api/[controller]")]
public class PeoplesController : ControllerBase
{
    private static List<People> peoples = new();

    [HttpGet]
    public IEnumerable<People> Get() => peoples;

    [HttpPost]
    public IActionResult Create(People p)
    {
        p.Id = peoples.Count > 0 ? peoples.Max(x => x.Id) + 1 : 1;
        peoples.Add(p);
        return CreatedAtAction(nameof(GetById), new { id = p.Id }, p);
    }

    [HttpGet("{id}")]
    public People GetById(int id) => peoples.FirstOrDefault(x => x.Id == id)!;

    [HttpPut("{id}")]
    public IActionResult Update(int id, People p)
    {
        var existing = peoples.FirstOrDefault(x => x.Id == id);
        if (existing == null) return NotFound();
        existing.Name = p.Name;
        existing.Age = p.Age;
        existing.Sex = p.Sex;
        existing.Birthdate = p.Birthdate;
        existing.PhoneNumber = p.PhoneNumber;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var existing = peoples.FirstOrDefault(x => x.Id == id);
        if (existing == null) return NotFound();
        peoples.Remove(existing);
        return NoContent();
    }
}
