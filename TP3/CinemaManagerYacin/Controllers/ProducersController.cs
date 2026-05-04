using CinemaManagerYacin.Models.Cinema;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaManagerYacin.Controllers;

public class ProducersController : Controller
{
    private readonly CinemaDbContext _context;

    public ProducersController(CinemaDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Producers.ToListAsync());
    }

    public async Task<IActionResult> ProdsAndTheirMovies()
    {
        var producers = _context.Producers.Include(p => p.Movies);
        return View(await producers.ToListAsync());
    }

    public async Task<IActionResult> ProdsAndTheirMovies_UsingModel()
    {
        var rows =
            from producer in _context.Producers
            join movie in _context.Movies on producer.Id equals movie.ProducerId
            select new ProdMovie
            {
                mTitle = movie.Title,
                mGenre = movie.Genre,
                pName = producer.Name,
                pNat = producer.Nationality
            };

        return View(await rows.ToListAsync());
    }

    public async Task<IActionResult> MyMovies(int id)
    {
        var rows =
            from producer in _context.Producers
            join movie in _context.Movies on producer.Id equals movie.ProducerId
            where producer.Id == id
            select new ProdMovie
            {
                mTitle = movie.Title,
                mGenre = movie.Genre,
                pName = producer.Name,
                pNat = producer.Nationality
            };

        var producerName = await _context.Producers
            .Where(p => p.Id == id)
            .Select(p => p.Name)
            .FirstOrDefaultAsync();

        ViewData["ProducerName"] = producerName;
        return View(await rows.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var producer = await _context.Producers.FirstOrDefaultAsync(m => m.Id == id);
        if (producer == null)
        {
            return NotFound();
        }

        return View(producer);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Nationality,Email")] Producer producer)
    {
        if (ModelState.IsValid)
        {
            _context.Add(producer);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(producer);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var producer = await _context.Producers.FindAsync(id);
        if (producer == null)
        {
            return NotFound();
        }

        return View(producer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Nationality,Email")] Producer producer)
    {
        if (id != producer.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(producer);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProducerExists(producer.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(producer);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var producer = await _context.Producers.FirstOrDefaultAsync(m => m.Id == id);
        if (producer == null)
        {
            return NotFound();
        }

        return View(producer);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var producer = await _context.Producers.FindAsync(id);
        if (producer != null)
        {
            _context.Producers.Remove(producer);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProducerExists(int id)
    {
        return _context.Producers.Any(e => e.Id == id);
    }
}
