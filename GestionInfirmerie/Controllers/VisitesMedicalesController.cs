
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionInfirmerie.Models;
using GestionInfirmerie.Data;

public class VisitesMedicalesController : Controller
{
    private readonly ApplicationDbContext _context;

    public VisitesMedicalesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: VISITEMEDICALES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.VisitesMedicales.ToListAsync());
    }

    // GET: VISITEMEDICALES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var visitemedicale = await _context.VisitesMedicales
            .FirstOrDefaultAsync(m => m.Id == id);
        if (visitemedicale == null)
        {
            return NotFound();
        }

        return View(visitemedicale);
    }

    // GET: VISITEMEDICALES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: VISITEMEDICALES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,DateVisite,TypeVisite,MedecinTraitant,Observations,Aptitude,ProchaineVisite,TraitementPrescrit,EmployeId,Employe")] VisiteMedicale visitemedicale)
    {
        if (ModelState.IsValid)
        {
            _context.Add(visitemedicale);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(visitemedicale);
    }

    // GET: VISITEMEDICALES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var visitemedicale = await _context.VisitesMedicales.FindAsync(id);
        if (visitemedicale == null)
        {
            return NotFound();
        }
        return View(visitemedicale);
    }

    // POST: VISITEMEDICALES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,DateVisite,TypeVisite,MedecinTraitant,Observations,Aptitude,ProchaineVisite,TraitementPrescrit,EmployeId,Employe")] VisiteMedicale visitemedicale)
    {
        if (id != visitemedicale.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(visitemedicale);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VisiteMedicaleExists(visitemedicale.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(visitemedicale);
    }

    // GET: VISITEMEDICALES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var visitemedicale = await _context.VisitesMedicales
            .FirstOrDefaultAsync(m => m.Id == id);
        if (visitemedicale == null)
        {
            return NotFound();
        }

        return View(visitemedicale);
    }

    // POST: VISITEMEDICALES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var visitemedicale = await _context.VisitesMedicales.FindAsync(id);
        if (visitemedicale != null)
        {
            _context.VisitesMedicales.Remove(visitemedicale);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool VisiteMedicaleExists(int? id)
    {
        return _context.VisitesMedicales.Any(e => e.Id == id);
    }
}
