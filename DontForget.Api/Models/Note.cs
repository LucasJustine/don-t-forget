using DontForget.Shared;
using System.ComponentModel.DataAnnotations;

namespace DontForget.Api.Models;
public class Note
{
    public long Id { get; set; }

    [Required, MaxLength(10_000)]
    public string Content { get; set; } = "";

    public NoteType Type { get; set; } = NoteType.Text;
}