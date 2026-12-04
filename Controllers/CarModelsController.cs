using Microsoft.AspNetCore.Mvc;
using SOA_CA2_Adil.Data;
using SOA_CA2_Adil.Dtos;
using SOA_CA2_Adil.Models;

namespace SOA_CA2_Adil.Controllers;

[ApiController]
[Route("api/models")]
public class CarModelsController(ICarRepository repository) : ControllerBase
{
    /// <summary>Lists all matching models.</summary>
    [HttpGet]
    public async Task<ActionResult<List<CarModelDto>>> List() =>
        await repository.ListCarModelsAsync();

    /// <summary>Gets a single model by ID.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CarModelDto>> Get(int id)
    {
        var item = await repository.GetCarModelAsync(id);
        return item is null ? NotFound() : item;
    }

    /// <summary>Creates a model. Requires X-Api-Key.</summary>
    [HttpPost]
    public async Task<ActionResult<CarModelDto>> Create(CarModelCreateDto input)
    {
        if (await repository.GetMakeAsync(input.MakeId) is null)
            return BadRequest(new ProblemDetails { Title = "The referenced make does not exist." });

        var item = new CarModel
        {
            Name = input.Name,
            MakeId = input.MakeId,
        };
        try
        {
            var id = await repository.AddCarModelAsync(item);
            return CreatedAtAction(nameof(Get), new { id }, await repository.GetCarModelAsync(id));
        }
        catch (Exception error) when (CarRepository.IsRelationshipConflict(error))
        {
            return Conflict(new ProblemDetails { Title = "The parent record changed while saving." });
        }
    }

    /// <summary>Updates a model. Requires X-Api-Key.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CarModelUpdateDto input)
    {
        if (await repository.GetMakeAsync(input.MakeId) is null)
            return BadRequest(new ProblemDetails { Title = "The referenced make does not exist." });

        var item = new CarModel
        {
            Id = id,
            Name = input.Name,
            MakeId = input.MakeId,
        };
        try
        {
            return await repository.UpdateCarModelAsync(item) ? NoContent() : NotFound();
        }
        catch (Exception error) when (CarRepository.IsRelationshipConflict(error))
        {
            return Conflict(new ProblemDetails { Title = "The parent record changed while saving." });
        }
    }

    /// <summary>Deletes a model. Requires X-Api-Key.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            return await repository.DeleteCarModelAsync(id) ? NoContent() : NotFound();
        }
        catch (Exception error) when (CarRepository.IsRelationshipConflict(error))
        {
            return Conflict(new ProblemDetails { Title = "Remove or reassign dependent records first." });
        }
    }
}
