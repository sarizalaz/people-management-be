using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PeopleApi.Models; // כדי לזהות את Person
using PeopleApi.Data;
using PeopleApi.Services;   // כדי לזהות את PeopleDbContext

[ApiController]
[Route("api/[controller]")]
public class PeopleController : ControllerBase
{
    private readonly PersonService _service;

    public PeopleController(PersonService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Person>>> GetAll()
    {
        return await _service.GetAllAsync();
    }

    [HttpPost]
    public async Task<ActionResult> Create(Person person)
    {
        await _service.AddAsync(person);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return Ok();
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Person person)
    {
        if (id != person.Id)
            return BadRequest("ID mismatch");

        await _service.UpdateAsync(person);
        return Ok();
    }

}

