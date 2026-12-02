using CommunityToolkit.Mvvm.Messaging;
using DontForget.App.Messages;
using DontForget.App.Services;
using DontForget.Shared;

namespace DontForget.App.ViewModels;

public class AddNoteViewModel(NotesApiClient api) : NoteFormViewModel
{
    protected override Task<SaveNoteResult> SubmitAsync(string content, NoteType type)
        => api.CreateNoteAsync(content, type);

    protected override async Task OnSavedAsync()
    {
        ResetForm();
        WeakReferenceMessenger.Default.Send(new NotesChangedMessage());
        await Shell.Current.GoToAsync("//NotesPage");
    }
}
