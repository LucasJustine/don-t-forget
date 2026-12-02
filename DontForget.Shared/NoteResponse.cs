using System.Text.Json.Serialization;

namespace DontForget.Shared;

public record NoteResponse(long Id, string Content, NoteType Type)
{
    [JsonIgnore]
    public bool IsLink => Type == NoteType.Link;
}
