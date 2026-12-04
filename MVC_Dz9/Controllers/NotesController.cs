using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Dz9.Data;
using MVC_Dz9.Models;

namespace MVC_Dz9.Controllers;

[Authorize]
public class NotesController : Controller
{
    private readonly AppDbContext _db;

    public NotesController(AppDbContext db)
    {
        _db = db;
    }

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index(string? search)
    {
        var notes = _db.Notes.Where(n => n.UserId == UserId);

        if (!string.IsNullOrWhiteSpace(search))
            notes = notes.Where(n => n.Title.Contains(search) || n.Content!.Contains(search));

        ViewData["Search"] = search;
        return View(await notes.OrderByDescending(n => n.CreatedAt).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create(string title, string? content)
    {
        if (!string.IsNullOrWhiteSpace(title))
        {
            _db.Notes.Add(new Note { Title = title, Content = content, UserId = UserId });
            await _db.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var note = await _db.Notes.FirstOrDefaultAsync(n => n.Id == id && n.UserId == UserId);

        if (note != null)
        {
            _db.Notes.Remove(note);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }
}
