using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using DontForget.App.Messages;
using DontForget.App.Services;
using DontForget.Shared;

namespace DontForget.App.ViewModels;

[QueryProperty(nameof(NoteId), "id")]
public partial class EditNoteViewModel(NotesApiClient api) : NoteFormViewModel
{
    public override string SubmitText => "Enregistrer les modifications";

    [ObservableProperty]
    public partial long NoteId { get; set; }

    // Appelé par le toolkit quand NoteId reçoit sa valeur (après la création de la page).
    partial void OnNoteIdChanged(long value) => _ = LoadAsync(value);

    private async Task LoadAsync(long id)
    {
        IsSaving = true;
        try
        {
            var note = await api.GetNoteAsync(id);

            if (note is null)
            {
                ErrorMessage = "Cette note n'existe plus.";
                return;
            }

            Content = note.Content;
            SelectedType = note.Type;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            ErrorMessage = "Impossible de joindre le serveur.";
        }
        finally
        {
            IsSaving = false;
        }
    }

    protected override Task<SaveNoteResult> SubmitAsync(string content, NoteType type)
        => api.UpdateNoteAsync(NoteId, content, type);

    protected override async Task OnSavedAsync()
    {
        WeakReferenceMessenger.Default.Send(new NotesChangedMessage());
        await Shell.Current.GoToAsync("..");
    }
}
