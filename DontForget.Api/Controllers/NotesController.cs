using DontForget.Api.Exceptions;
using DontForget.Api.Http.Requests;
using DontForget.Api.Http.Utils;
using DontForget.Api.Models;
using DontForget.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DontForget.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotesController(DontForgetContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedList<NoteResponse>>> GetAll([FromQuery] PageParameters pageParameters)
    {
        var query = db.Notes.AsNoTracking()
            .OrderByDescending(n => n.Id)
            .Select(n => new NoteResponse(n.Id, n.Content, n.Type));
        return await query.ToPagedListAsync(pageParameters.Page, pageParameters.PageSize);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<NoteResponse>> GetById(long id)
    {
        var note = await db.Notes.AsNoTracking().FirstOrDefaultAsync(n => n.Id == id)
            ?? throw new NotFoundException($"La note {id} est introuvable.");
        return note.ToResponse();
    }

    [HttpPost]
    public async Task<ActionResult<NoteResponse>> Create(NoteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Content))
            return EmptyContent();

        var note = new Note
        {
            Content = request.Content.Trim(),
            Type = Enum.Parse<NoteType>(request.Type, ignoreCase: true)
        };
        db.Notes.Add(note);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = note.Id }, note.ToResponse());
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, NoteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Content))
            return EmptyContent();

        var note = await db.Notes.FindAsync(id)
            ?? throw new NotFoundException($"La note {id} est introuvable.");

        note.Content = request.Content.Trim();
        note.Type = Enum.Parse<NoteType>(request.Type, ignoreCase: true);
        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var note = await db.Notes.FindAsync(id)
            ?? throw new NotFoundException($"La note {id} est introuvable.");

        db.Notes.Remove(note);
        await db.SaveChangesAsync();

        return NoContent();
    }

    private ActionResult EmptyContent()
    {
        ModelState.AddModelError("content", "Le contenu ne peut pas être vide.");
        return ValidationProblem(ModelState);
    }
}
