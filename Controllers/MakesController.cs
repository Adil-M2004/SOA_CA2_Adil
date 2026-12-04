
using Microsoft.AspNetCore.Mvc;
using SOA_CA2_Adil.Data;
using SOA_CA2_Adil.Dtos;
using SOA_CA2_Adil.Models;

namespace SOA_CA2_Adil.Controllers;

[ApiController]
[Route("api/makes")]
public class MakesController(ICarRepository repository) : ControllerBase
{
    /// <summary>Lists all matching makes.</summary>
    [HttpGet]
    public async Task<ActionResult<List<MakeDto>>> List() =>
        await repository.ListMakesAsync();

    /// <summary>Gets a single make by ID.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<MakeDto>> Get(int id)
    {
        var item = await repository.GetMakeAsync(id);
        return item is null ? NotFound() : item;
    }

    /// <summary>Creates a make. Requires X-Api-Key.</summary>
    [HttpPost]
    public async Task<ActionResult<MakeDto>> Create(MakeCreateDto input)
    {
        var item = new Make
        {
            Name = input.Name,
        };
        var id = await repository.AddMakeAsync(item);
        return CreatedAtAction(nameof(Get), new { id }, await repository.GetMakeAsync(id));
    }

    /// <summary>Updates a make. Requires X-Api-Key.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, MakeUpdateDto input)
    {
        var item = new Make
        {
            Id = id,
            Name = input.Name,
        };
        return await repository.UpdateMakeAsync(item) ? NoContent() : NotFound();
    }

    /// <summary>Deletes a make. Requires X-Api-Key.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            return await repository.DeleteMakeAsync(id) ? NoContent() : NotFound();
        }
        catch (Exception error) when (CarRepository.IsRelationshipConflict(error))
        {
            return Conflict(new ProblemDetails { Title = "Remove or reassign dependent records first." });
        }
    }
}
