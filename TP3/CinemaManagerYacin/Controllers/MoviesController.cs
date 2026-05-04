using CinemaManagerYacin.Models.Cinema;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaManagerYacin.Controllers;

public class MoviesController : Controller
{
    private readonly CinemaDbContext _context;

    public MoviesController(CinemaDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var movies = _context.Movies.Include(m => m.Producer);
        return View(await movies.ToListAsync());
    }

    public async Task<IActionResult> MoviesAndTheirProds()
    {
        var movies = _context.Movies.Include(m => m.Producer);
        return View(await movies.ToListAsync());
    }

    public async Task<IActionResult> MoviesAndTheirProds_UsingModel()
    {
        var movies =
            from movie in _context.Movies
            join producer in _context.Producers on movie.ProducerId equals producer.Id
            select new ProdMovie
            {
                mTitle = movie.Title,
                mGenre = movie.Genre,
                pName = producer.Name,
                pNat = producer.Nationality
            };

        return View(await movies.ToListAsync());
    }

    [Route("Movies/SearchByTitle/{critere?}")]
    public async Task<IActionResult> SearchByTitle(string? critere)
    {
        var movies = _context.Movies.Include(m => m.Producer).AsQueryable();

        if (!string.IsNullOrWhiteSpace(critere))
        {
            movies = movies.Where(m => m.Title.Contains(critere));
        }

        ViewData["critere"] = critere;
        return View(await movies.ToListAsync());
    }

    [Route("Movies/SearchByGenre/{critere?}")]
    public async Task<IActionResult> SearchByGenre(string? critere)
    {
        var movies = _context.Movies.Include(m => m.Producer).AsQueryable();

        if (!string.IsNullOrWhiteSpace(critere))
        {
            movies = movies.Where(m => m.Genre.Contains(critere));
        }

        ViewData["critere"] = critere;
        return View(await movies.ToListAsync());
    }

    public async Task<IActionResult> SearchBy2(string? movieGenre, string? searchString)
    {
        var genres = await _context.Movies
            .Select(m => m.Genre)
            .Distinct()
            .OrderBy(g => g)
            .ToListAsync();

        genres.Insert(0, "All");
        ViewData["movieGenre"] = new SelectList(genres, movieGenre ?? "All");
        ViewData["searchString"] = searchString;

        var movies = _context.Movies.Include(m => m.Producer).AsQueryable();

        if (!string.IsNullOrWhiteSpace(movieGenre) && movieGenre != "All")
        {
            movies = movies.Where(m => m.Genre == movieGenre);
        }

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            movies = movies.Where(m => m.Title.Contains(searchString));
        }

        return View(await movies.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movies
            .Include(m => m.Producer)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    public IActionResult Create()
    {
        ViewData["ProducerId"] = new SelectList(_context.Producers, "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,Genre,ProducerId")] Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Add(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["ProducerId"] = new SelectList(_context.Producers, "Id", "Name", movie.ProducerId);
        return View(movie);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        ViewData["ProducerId"] = new SelectList(_context.Producers, "Id", "Name", movie.ProducerId);
        return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Genre,ProducerId")] Movie movie)
    {
        if (id != movie.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(movie);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovieExists(movie.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        ViewData["ProducerId"] = new SelectList(_context.Producers, "Id", "Name", movie.ProducerId);
        return View(movie);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movies
            .Include(m => m.Producer)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie != null)
        {
            _context.Movies.Remove(movie);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MovieExists(int id)
    {
        return _context.Movies.Any(e => e.Id == id);
    }
}
