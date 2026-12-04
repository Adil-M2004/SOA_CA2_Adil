using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SOA_CA2_Adil.Models;
using SOA_CA2_Adil.Data;

[Route("api/[controller]")]
[ApiController]
public class ListingsController : ControllerBase
{
    private readonly CarContext _context;
    public ListingsController(CarContext context)
    {
        _context = context;
    }

    // GET: api/Listing
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Listing>>> GetListing()
    {
        return await _context.Listings.ToListAsync();
    }

    // GET: api/Listing/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Listing>> GetListing(int id)
    {
        var listing = await _context.Listings.FindAsync(id);

        if (listing == null)
        {
            return NotFound();
        }

        return listing;
    }

    // PUT: api/Listing/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutListing(int? id, Listing listing)
    {
        if (id != listing.Id)
        {
            return BadRequest();
        }

        _context.Entry(listing).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ListingExists(id))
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

    // POST: api/Listing
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Listing>> PostListing(Listing listing)
    {
        _context.Listings.Add(listing);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetListing", new { id = listing.Id }, listing);
    }

    // DELETE: api/Listing/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteListing(int? id)
    {
        var listing = await _context.Listings.FindAsync(id);
        if (listing == null)
        {
            return NotFound();
        }

        _context.Listings.Remove(listing);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ListingExists(int? id)
    {
        return _context.Listings.Any(e => e.Id == id);
    }
}
