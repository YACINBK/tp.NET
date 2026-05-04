using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestoManagerYacin.Models.RestosModel;

namespace RestoManagerYacin.Controllers;

public class RestaurantsController : Controller
{
    private readonly RestosDbContext _context;

    public RestaurantsController(RestosDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var restaurants = _context.Restaurants.Include(r => r.LeProprio);
        return View(await restaurants.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var restaurant = await _context.Restaurants
            .Include(r => r.LeProprio)
            .Include(r => r.LesAvis)
            .FirstOrDefaultAsync(m => m.CodeResto == id);
        if (restaurant == null)
        {
            return NotFound();
        }

        return View(restaurant);
    }

    public IActionResult Create()
    {
        ViewData["NumProp"] = new SelectList(_context.Proprietaires, "Numero", "Nom");
        return View(new Restaurant { Specialite = "Tunisienne" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CodeResto,NomResto,Ville,Tel,NumProp")] Restaurant restaurant)
    {
        if (ModelState.IsValid)
        {
            restaurant.Specialite = "Tunisienne";
            _context.Add(restaurant);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["NumProp"] = new SelectList(_context.Proprietaires, "Numero", "Nom", restaurant.NumProp);
        return View(restaurant);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var restaurant = await _context.Restaurants.FindAsync(id);
        if (restaurant == null)
        {
            return NotFound();
        }

        ViewData["NumProp"] = new SelectList(_context.Proprietaires, "Numero", "Nom", restaurant.NumProp);
        return View(restaurant);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("CodeResto,NomResto,Specialite,Ville,Tel,NumProp")] Restaurant restaurant)
    {
        if (id != restaurant.CodeResto)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(restaurant);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RestaurantExists(restaurant.CodeResto))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        ViewData["NumProp"] = new SelectList(_context.Proprietaires, "Numero", "Nom", restaurant.NumProp);
        return View(restaurant);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var restaurant = await _context.Restaurants
            .Include(r => r.LeProprio)
            .FirstOrDefaultAsync(m => m.CodeResto == id);
        if (restaurant == null)
        {
            return NotFound();
        }

        return View(restaurant);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var restaurant = await _context.Restaurants.FindAsync(id);
        if (restaurant != null)
        {
            _context.Restaurants.Remove(restaurant);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> AvisParRestaurantNavigation()
    {
        var restaurants = _context.Restaurants.Include(r => r.LesAvis);
        return View(await restaurants.ToListAsync());
    }

    public async Task<IActionResult> AvisByRestaurant(int id)
    {
        var rows =
            from restaurant in _context.Restaurants
            join avis in _context.Avis on restaurant.CodeResto equals avis.NumResto
            where restaurant.CodeResto == id
            select new RestaurantAvisViewModel
            {
                NomResto = restaurant.NomResto,
                NomPersonne = avis.NomPersonne,
                Note = avis.Note,
                Commentaire = avis.Commentaire
            };

        ViewData["Restaurant"] = await _context.Restaurants
            .Where(r => r.CodeResto == id)
            .Select(r => r.NomResto)
            .FirstOrDefaultAsync();

        return View(await rows.ToListAsync());
    }

    public async Task<IActionResult> RestaurantsAvecBonneMoyenne()
    {
        var rows =
            from restaurant in _context.Restaurants
            join avis in _context.Avis on restaurant.CodeResto equals avis.NumResto
            group avis by new { restaurant.CodeResto, restaurant.NomResto, restaurant.Ville } into grouped
            let moyenne = grouped.Average(a => a.Note)
            where moyenne >= 3.5
            select new RestaurantMoyenneViewModel
            {
                CodeResto = grouped.Key.CodeResto,
                NomResto = grouped.Key.NomResto,
                Ville = grouped.Key.Ville,
                Moyenne = moyenne
            };

        return View(await rows.ToListAsync());
    }

    private bool RestaurantExists(int id)
    {
        return _context.Restaurants.Any(e => e.CodeResto == id);
    }
}
