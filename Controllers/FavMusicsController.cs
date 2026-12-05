using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalProjectApi.Models;

[Route("api/[controller]")]
[ApiController]
public class FavMusicsController : ControllerBase
{
    private readonly FinalProjectApiContext _context;
    public FavMusicsController(FinalProjectApiContext context)
    {
        _context = context;
    }

    // GET: api/Hobbies -> first 5 rows
    // GET: api/Hobbies/0 -> first 5 rows
    // GET: api/Hobbies/3 -> row with Id 3 (as a one-item list), or 404
    [HttpGet]
    [HttpGet("{id}")]
    public async Task<ActionResult<IEnumerable<FavMusic>>> GetFavMusic(int? id)
    {
        if (id is null || id == 0)
        {
            return await _context.FavMusic
            .OrderBy(f => f.Id)
            .Take(5)
            .ToListAsync();
        }
        var favmusic = await _context.FavMusic.FindAsync(id);
        if (favmusic is null)
        {
            return NotFound();
        }
        return new List<FavMusic> { favmusic };
    }

    // PUT: api/FavMusic/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutFavMusic(int? id, FavMusic favmusic)
    {
        if (id != favmusic.Id)
        {
            return BadRequest();
        }

        _context.Entry(favmusic).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!FavMusicExists(id))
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

    // POST: api/FavMusic
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<FavMusic>> PostFavMusic(FavMusic favmusic)
    {
        _context.FavMusic.Add(favmusic);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetFavMusic", new { id = favmusic.Id }, favmusic);
    }

    // DELETE: api/FavMusic/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFavMusic(int? id)
    {
        var favmusic = await _context.FavMusic.FindAsync(id);
        if (favmusic == null)
        {
            return NotFound();
        }

        _context.FavMusic.Remove(favmusic);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool FavMusicExists(int? id)
    {
        return _context.FavMusic.Any(e => e.Id == id);
    }
}
