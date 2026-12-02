using DontForget.Api.Validation;
using DontForget.Shared;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DontForget.Api.Http.Requests;

public class NoteRequest
{
    [Required, MaxLength(10_000)]
    public string Content { get; set; } = "";

    [JsonConverter(typeof(LenientStringConverter))]
    [Required, ValidEnum(typeof(NoteType))]
    public string Type { get; set; } = nameof(NoteType.Text);
}
