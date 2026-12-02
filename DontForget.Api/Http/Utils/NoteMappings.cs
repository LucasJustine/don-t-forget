using DontForget.Api.Models;
using DontForget.Shared;

namespace DontForget.Api.Http.Utils;

public static class NoteMappings
{
    public static NoteResponse ToResponse(this Note note) => new(note.Id, note.Content, note.Type);
}
