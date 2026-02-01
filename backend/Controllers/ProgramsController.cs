using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProgramsController : ControllerBase
{
    private readonly MongoDbService _mongoDbService;

    public ProgramsController(MongoDbService mongoDbService) =>
        _mongoDbService = mongoDbService;

    [HttpGet]
    public async Task<List<ProgramEntity>> Get() =>
        await _mongoDbService.GetAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<ProgramEntity>> Get(string id)
    {
        var program = await _mongoDbService.GetAsync(id);
        if (program is null) return NotFound();
        return program;
    }

    [HttpPost]
    public async Task<IActionResult> Post(ProgramEntity newProgram)
    {
        await _mongoDbService.CreateAsync(newProgram);
        return CreatedAtAction(nameof(Get), new { id = newProgram.Id }, newProgram);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, ProgramEntity updatedProgram)
    {
        var program = await _mongoDbService.GetAsync(id);
        if (program is null) return NotFound();

        updatedProgram.Id = program.Id;
        await _mongoDbService.UpdateAsync(id, updatedProgram);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var program = await _mongoDbService.GetAsync(id);
        if (program is null) return NotFound();

        await _mongoDbService.RemoveAsync(id);
        return NoContent();
    }
}
