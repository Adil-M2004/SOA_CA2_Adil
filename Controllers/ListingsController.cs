using Microsoft.AspNetCore.Mvc;
using SOA_CA2_Adil.Data;
using SOA_CA2_Adil.Dtos;
using SOA_CA2_Adil.Models;
using System.ComponentModel.DataAnnotations;

namespace SOA_CA2_Adil.Controllers;

[ApiController]
[Route("api/listings")]
public class ListingsController(ICarRepository repository) : ControllerBase
{
    /// <summary>Lists all matching listings.</summary>
    [HttpGet]
    public async Task<ActionResult<List<ListingDto>>> List([FromQuery] int? makeId, [FromQuery, Range(0, int.MaxValue)] int? maxPriceEuro) =>
        await repository.ListListingsAsync(makeId, maxPriceEuro);

    /// <summary>Gets a single listing by ID.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ListingDto>> Get(int id)
    {
        var item = await repository.GetListingAsync(id);
        return item is null ? NotFound() : item;
    }

    /// <summary>Creates a listing. Requires X-Api-Key.</summary>
    [HttpPost]
    public async Task<ActionResult<ListingDto>> Create(ListingCreateDto input)
    {
        if (await repository.GetCarModelAsync(input.CarModelId) is null)
            return BadRequest(new ProblemDetails { Title = "The referenced carmodel does not exist." });

        var item = new Listing
        {
            Title = input.Title,
            Year = input.Year,
            PriceEuro = input.PriceEuro,
            MileageKm = input.MileageKm,
            CarModelId = input.CarModelId,
        };
        try
        {
            var id = await repository.AddListingAsync(item);
            return CreatedAtAction(nameof(Get), new { id }, await repository.GetListingAsync(id));
        }
        catch (Exception error) when (CarRepository.IsRelationshipConflict(error))
        {
            return Conflict(new ProblemDetails { Title = "The parent record changed while saving." });
        }
    }

    /// <summary>Updates a listing. Requires X-Api-Key.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ListingUpdateDto input)
    {
        if (await repository.GetCarModelAsync(input.CarModelId) is null)
            return BadRequest(new ProblemDetails { Title = "The referenced carmodel does not exist." });

        var item = new Listing
        {
            Id = id,
            Title = input.Title,
            Year = input.Year,
            PriceEuro = input.PriceEuro,
            MileageKm = input.MileageKm,
            CarModelId = input.CarModelId,
        };
        try
        {
            return await repository.UpdateListingAsync(item) ? NoContent() : NotFound();
        }
        catch (Exception error) when (CarRepository.IsRelationshipConflict(error))
        {
            return Conflict(new ProblemDetails { Title = "The parent record changed while saving." });
        }
    }

    /// <summary>Deletes a listing. Requires X-Api-Key.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        return await repository.DeleteListingAsync(id) ? NoContent() : NotFound();
    }
}
