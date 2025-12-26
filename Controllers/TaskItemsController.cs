using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechTest.Data;
using TechTest.Models;

namespace TechTest.Controllers;


public class TaskItemsController : Controller
{
    private readonly AppDbContext _db;

    public TaskItemsController(AppDbContext db)
    {
        _db = db;
    }

    // GET: /TaskItems
    public async Task<IActionResult> Index()
    {
        var items = await _db.TaskItems
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return View(items);
    }

    // GET: /TaskItems/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var item = await _db.TaskItems.FirstOrDefaultAsync(m => m.Id == id);
        if (item == null) return NotFound();

        return View(item);
    }

    // GET: /TaskItems/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: /TaskItems/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,IsDone")] TaskItem taskItem)
    {
        if (!ModelState.IsValid) return View(taskItem);

        taskItem.CreatedAt = DateTime.UtcNow;
        _db.Add(taskItem);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Tâche créée.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /TaskItems/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var item = await _db.TaskItems.FindAsync(id);
        if (item == null) return NotFound();

        return View(item);
    }

    // POST: /TaskItems/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,IsDone,CreatedAt")] TaskItem taskItem)
    {
        if (id != taskItem.Id) return NotFound();
        if (!ModelState.IsValid) return View(taskItem);

        try
        {
            _db.Update(taskItem);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var exists = await _db.TaskItems.AnyAsync(e => e.Id == taskItem.Id);
            if (!exists) return NotFound();
            throw;
        }

        TempData["Success"] = "Tâche modifiée.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /TaskItems/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var item = await _db.TaskItems.FirstOrDefaultAsync(m => m.Id == id);
        if (item == null) return NotFound();

        return View(item);
    }

    // POST: /TaskItems/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _db.TaskItems.FindAsync(id);
        if (item != null)
        {
            _db.TaskItems.Remove(item);
            await _db.SaveChangesAsync();
        }

        TempData["Success"] = "Tâche supprimée.";
        return RedirectToAction(nameof(Index));
    }
}
