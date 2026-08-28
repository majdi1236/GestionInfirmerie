
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionInfirmerie.Models;
using GestionInfirmerie.Data;

public class AccidentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AccidentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ACCIDENTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Accidents.ToListAsync());
    }

    // GET: ACCIDENTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var accident = await _context.Accidents
            .FirstOrDefaultAsync(m => m.Id == id);
        if (accident == null)
        {
            return NotFound();
        }

        return View(accident);
    }

    // GET: ACCIDENTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ACCIDENTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,DateAccident,LieuAccident,DescriptionAccident,Gravite,PartieCorpsAffectee,ArretTravail,NombreJoursArret,MesuresPrises,EmployeId,Employe")] Accident accident)
    {
        if (ModelState.IsValid)
        {
            _context.Add(accident);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(accident);
    }

    // GET: ACCIDENTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var accident = await _context.Accidents.FindAsync(id);
        if (accident == null)
        {
            return NotFound();
        }
        return View(accident);
    }

    // POST: ACCIDENTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,DateAccident,LieuAccident,DescriptionAccident,Gravite,PartieCorpsAffectee,ArretTravail,NombreJoursArret,MesuresPrises,EmployeId,Employe")] Accident accident)
    {
        if (id != accident.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(accident);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AccidentExists(accident.Id))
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
        return View(accident);
    }

    // GET: ACCIDENTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var accident = await _context.Accidents
            .FirstOrDefaultAsync(m => m.Id == id);
        if (accident == null)
        {
            return NotFound();
        }

        return View(accident);
    }

    // POST: ACCIDENTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var accident = await _context.Accidents.FindAsync(id);
        if (accident != null)
        {
            _context.Accidents.Remove(accident);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AccidentExists(int? id)
    {
        return _context.Accidents.Any(e => e.Id == id);
    }
}
