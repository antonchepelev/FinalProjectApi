using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalProjectApi.Models;

[Route("api/[controller]")]
[ApiController]
public class FavoriteMoviesController : ControllerBase
{
    private readonly FinalProjectApiContext _context;

    public FavoriteMoviesController(FinalProjectApiContext context)
    {
        _context = context;
    }

    // GET: api/FavoriteMovies  or  api/FavoriteMovies/5
    [HttpGet]
    [HttpGet("{id}")]
    public async Task<ActionResult<IEnumerable<FavoriteMovie>>> GetFavoriteMovie(int? id)
    {
        if (id is null || id == 0)
        {
            return await _context.FavoriteMovie
                .OrderBy(m => m.Id)
                .Take(5)
                .ToListAsync();
        }

        var favoriteMovie = await _context.FavoriteMovie.FindAsync(id);

        if (favoriteMovie is null)
        {
            return NotFound();
        }

        return new List<FavoriteMovie> { favoriteMovie };
    }

    // POST: api/FavoriteMovies
    [HttpPost]
    public async Task<ActionResult<FavoriteMovie>> PostFavoriteMovie(FavoriteMovie favoriteMovie)
    {
        _context.FavoriteMovie.Add(favoriteMovie);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetFavoriteMovie", new { id = favoriteMovie.Id }, favoriteMovie);
    }

    // PUT: api/FavoriteMovies/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutFavoriteMovie(int id, FavoriteMovie favoriteMovie)
    {
        if (id != favoriteMovie.Id)
        {
            return BadRequest();
        }

        _context.Entry(favoriteMovie).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!FavoriteMovieExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/FavoriteMovies/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFavoriteMovie(int id)
    {
        var favoriteMovie = await _context.FavoriteMovie.FindAsync(id);
        if (favoriteMovie is null)
        {
            return NotFound();
        }

        _context.FavoriteMovie.Remove(favoriteMovie);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool FavoriteMovieExists(int id)
    {
        return _context.FavoriteMovie.Any(e => e.Id == id);
    }
}

