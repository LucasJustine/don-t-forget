using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using DontForget.Shared;

namespace DontForget.App.Services;

public class NotesApiClient(HttpClient http)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<PagedList<NoteResponse>> GetNotesAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var result = await http.GetFromJsonAsync<PagedList<NoteResponse>>(
            $"api/notes?page={page}&pageSize={pageSize}", JsonOptions, ct);

        return result ?? new PagedList<NoteResponse>([], page, pageSize, 0);
    }

    /// <summary>Lit une note. Renvoie null si elle n'existe pas (404).</summary>
    public async Task<NoteResponse?> GetNoteAsync(long id, CancellationToken ct = default)
    {
        var response = await http.GetAsync($"api/notes/{id}", ct);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<NoteResponse>(JsonOptions, ct);
    }

    public async Task<SaveNoteResult> CreateNoteAsync(
        string content, NoteType type, CancellationToken ct = default)
    {
        var response = await http.PostAsJsonAsync(
            "api/notes", new { content, type = type.ToString() }, JsonOptions, ct);

        if (response.IsSuccessStatusCode)
            return new SaveNoteResult(await response.Content.ReadFromJsonAsync<NoteResponse>(JsonOptions, ct));

        return await ReadErrorsAsync(response, ct);
    }

    public async Task<SaveNoteResult> UpdateNoteAsync(
        long id, string content, NoteType type, CancellationToken ct = default)
    {
        var response = await http.PutAsJsonAsync(
            $"api/notes/{id}", new { content, type = type.ToString() }, JsonOptions, ct);

        if (response.IsSuccessStatusCode)
            return new SaveNoteResult(null);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return new SaveNoteResult(null, null, "Cette note n'existe plus.");

        return await ReadErrorsAsync(response, ct);
    }

    /// <summary>
    /// Lit un ValidationProblemDetails ({ "errors": { "champ": ["message", ...] } }) :
    /// un message par champ (clé en minuscules), ou un message général si le format est inconnu.
    /// </summary>
    private static async Task<SaveNoteResult> ReadErrorsAsync(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));

            if (doc.RootElement.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
            {
                var fieldErrors = new Dictionary<string, string>();

                foreach (var field in errors.EnumerateObject())
                {
                    var messages = field.Value.EnumerateArray()
                        .Select(m => m.GetString())
                        .Where(m => !string.IsNullOrWhiteSpace(m));

                    fieldErrors[field.Name.ToLowerInvariant()] = string.Join(" ", messages);
                }

                if (fieldErrors.Count > 0)
                    return new SaveNoteResult(null, fieldErrors);
            }
        }
        catch (JsonException)
        {
        }

        return new SaveNoteResult(null, new Dictionary<string, string>(), "L'enregistrement a échoué.");
    }
}

public record SaveNoteResult(
    NoteResponse? Note,
    IReadOnlyDictionary<string, string>? FieldErrors = null,
    string? Error = null)
{
    public bool Succeeded => Error is null && (FieldErrors is null || FieldErrors.Count == 0);
}
