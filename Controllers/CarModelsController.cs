using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SOA_CA2_Adil.Models;
using SOA_CA2_Adil.Data;

[Route("api/[controller]")]
[ApiController]
public class CarModelsController : ControllerBase
{
    private readonly CarContext _context;
    public CarModelsController(CarContext context)
    {
        _context = context;
    }

    // GET: api/CarModel
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CarModel>>> GetCarModel()
    {
        return await _context.CarModels.ToListAsync();
    }

    // GET: api/CarModel/5
    [HttpGet("{id}")]
    public async Task<ActionResult<CarModel>> GetCarModel(int id)
    {
        var carmodel = await _context.CarModels.FindAsync(id);

        if (carmodel == null)
        {
            return NotFound();
        }

        return carmodel;
    }

    // PUT: api/CarModel/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCarModel(int? id, CarModel carmodel)
    {
        if (id != carmodel.Id)
        {
            return BadRequest();
        }

        _context.Entry(carmodel).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CarModelExists(id))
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

    // POST: api/CarModel
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<CarModel>> PostCarModel(CarModel carmodel)
    {
        _context.CarModels.Add(carmodel);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetCarModel", new { id = carmodel.Id }, carmodel);
    }

    // DELETE: api/CarModel/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCarModel(int? id)
    {
        var carmodel = await _context.CarModels.FindAsync(id);
        if (carmodel == null)
        {
            return NotFound();
        }

        _context.CarModels.Remove(carmodel);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CarModelExists(int? id)
    {
        return _context.CarModels.Any(e => e.Id == id);
    }
}
