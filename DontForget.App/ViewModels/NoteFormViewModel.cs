using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DontForget.App.Services;
using DontForget.Shared;

namespace DontForget.App.ViewModels;

/// <summary>
/// Logique commune du formulaire de note (création et modification).
/// Une classe fille dit seulement QUOI envoyer à l'API (<see cref="SubmitAsync"/>)
/// et QUOI faire ensuite (<see cref="OnSavedAsync"/>).
/// </summary>
public abstract partial class NoteFormViewModel : ObservableObject
{
    public IReadOnlyList<NoteType> Types { get; } = Enum.GetValues<NoteType>();

    public virtual string SubmitText => "Enregistrer";

    [ObservableProperty]
    public partial string Content { get; set; } = "";

    [ObservableProperty]
    public partial NoteType SelectedType { get; set; } = NoteType.Text;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasContentError))]
    public partial string? ContentError { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasTypeError))]
    public partial string? TypeError { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasErrorMessage))]
    public partial string? ErrorMessage { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    public partial bool IsSaving { get; set; }

    public bool HasContentError => !string.IsNullOrEmpty(ContentError);
    public bool HasTypeError => !string.IsNullOrEmpty(TypeError);
    public bool HasErrorMessage => !string.IsNullOrEmpty(ErrorMessage);

    /// <summary>Envoie la note à l'API (POST pour une création, PUT pour une modification...).</summary>
    protected abstract Task<SaveNoteResult> SubmitAsync(string content, NoteType type);

    /// <summary>Appelé quand l'enregistrement a réussi (navigation, message, remise à zéro...).</summary>
    protected abstract Task OnSavedAsync();

    private bool CanSave() => !IsSaving;

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        ClearErrors();

        if (string.IsNullOrWhiteSpace(Content))
        {
            ContentError = "Le contenu ne peut pas être vide.";
            return;
        }

        IsSaving = true;
        try
        {
            var result = await SubmitAsync(Content.Trim(), SelectedType);

            if (!result.Succeeded)
            {
                ShowErrors(result);
                return;
            }

            await OnSavedAsync();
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

    protected void ResetForm()
    {
        Content = "";
        SelectedType = NoteType.Text;
        ClearErrors();
    }

    private void ClearErrors()
    {
        ContentError = null;
        TypeError = null;
        ErrorMessage = null;
    }

    private void ShowErrors(SaveNoteResult result)
    {
        var general = new List<string>();

        foreach (var (field, message) in result.FieldErrors ?? new Dictionary<string, string>())
        {
            switch (field)
            {
                case "content": ContentError = message; break;
                case "type":    TypeError = message; break;
                default:        general.Add(message); break;
            }
        }

        if (result.Error is not null) general.Add(result.Error);

        ErrorMessage = general.Count > 0 ? string.Join(" ", general) : null;
    }
}
