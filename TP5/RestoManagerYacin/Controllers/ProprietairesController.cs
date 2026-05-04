using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestoManagerYacin.Models.RestosModel;

namespace RestoManagerYacin.Controllers;

public class ProprietairesController : Controller
{
    private readonly RestosDbContext _context;

    public ProprietairesController(RestosDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Proprietaires.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var proprietaire = await _context.Proprietaires
            .Include(p => p.LesRestos)
            .FirstOrDefaultAsync(m => m.Numero == id);
        if (proprietaire == null)
        {
            return NotFound();
        }

        return View(proprietaire);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Numero,Nom,Email,Gsm")] Proprietaire proprietaire)
    {
        if (ModelState.IsValid)
        {
            _context.Add(proprietaire);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(proprietaire);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var proprietaire = await _context.Proprietaires.FindAsync(id);
        if (proprietaire == null)
        {
            return NotFound();
        }

        return View(proprietaire);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Numero,Nom,Email,Gsm")] Proprietaire proprietaire)
    {
        if (id != proprietaire.Numero)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(proprietaire);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProprietaireExists(proprietaire.Numero))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(proprietaire);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var proprietaire = await _context.Proprietaires.FirstOrDefaultAsync(m => m.Numero == id);
        if (proprietaire == null)
        {
            return NotFound();
        }

        return View(proprietaire);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var proprietaire = await _context.Proprietaires.FindAsync(id);
        if (proprietaire != null)
        {
            _context.Proprietaires.Remove(proprietaire);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProprietaireExists(int id)
    {
        return _context.Proprietaires.Any(e => e.Numero == id);
    }
}
