
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionInfirmerie.Models;
using GestionInfirmerie.Data;

public class IncidentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public IncidentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: INCIDENTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Incidents.ToListAsync());
    }

    // GET: INCIDENTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var incident = await _context.Incidents
            .FirstOrDefaultAsync(m => m.Id == id);
        if (incident == null)
        {
            return NotFound();
        }

        return View(incident);
    }

    // GET: INCIDENTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: INCIDENTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,DateIncident,LieuIncident,Type,DescriptionIncident,ActionCorrective,Resolu,EmployeId,Employe")] Incident incident)
    {
        if (ModelState.IsValid)
        {
            _context.Add(incident);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(incident);
    }

    // GET: INCIDENTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var incident = await _context.Incidents.FindAsync(id);
        if (incident == null)
        {
            return NotFound();
        }
        return View(incident);
    }

    // POST: INCIDENTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,DateIncident,LieuIncident,Type,DescriptionIncident,ActionCorrective,Resolu,EmployeId,Employe")] Incident incident)
    {
        if (id != incident.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(incident);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!IncidentExists(incident.Id))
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
        return View(incident);
    }

    // GET: INCIDENTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var incident = await _context.Incidents
            .FirstOrDefaultAsync(m => m.Id == id);
        if (incident == null)
        {
            return NotFound();
        }

        return View(incident);
    }

    // POST: INCIDENTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var incident = await _context.Incidents.FindAsync(id);
        if (incident != null)
        {
            _context.Incidents.Remove(incident);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool IncidentExists(int? id)
    {
        return _context.Incidents.Any(e => e.Id == id);
    }
}
