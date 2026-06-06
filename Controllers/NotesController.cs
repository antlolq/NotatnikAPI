using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotatnikAPI.Data;
using NotatnikAPI.Models;
using System.Security.Claims;

namespace NotatnikAPI.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class NotesController : ControllerBase
{
    private readonly AppDbContext _context;
    public NotesController(AppDbContext context) => _context = context;

    private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

    [HttpGet]
    public IActionResult GetAll() => Ok(_context.Notes.Where(n => n.UserId == GetUserId()).ToList());

    [HttpPost]
    public IActionResult Create(Note note)
    {
        note.UserId = GetUserId();
        _context.Notes.Add(note);
        _context.SaveChanges();
        return Created($"/notes/{note.Id}", note);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Note note)
    {
        var existing = _context.Notes.FirstOrDefault(n => n.Id == id);
        if (existing == null) return NotFound();
        if (existing.UserId != GetUserId()) return StatusCode(403);
        
        existing.Content = note.Content;
        _context.SaveChanges();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var existing = _context.Notes.FirstOrDefault(n => n.Id == id);
        if (existing == null) return NotFound();
        if (existing.UserId != GetUserId()) return StatusCode(403);

        _context.Notes.Remove(existing);
        _context.SaveChanges();
        return NoContent();
    }
}