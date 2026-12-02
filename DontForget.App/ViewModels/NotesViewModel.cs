using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using DontForget.App.Messages;
using DontForget.App.Pages;
using DontForget.App.Services;
using DontForget.Shared;

namespace DontForget.App.ViewModels;

public partial class NotesViewModel : ObservableObject, IRecipient<NotesChangedMessage>
{
    private readonly NotesApiClient api;

    public NotesViewModel(NotesApiClient api)
    {
        this.api = api;
        WeakReferenceMessenger.Default.Register(this);
    }

    public void Receive(NotesChangedMessage message) => RefreshCommand.Execute(null);

    private const int PageSize = 20;

    private int _page;
    private bool _hasNextPage = true;
    private bool _isLoading;

    public ObservableCollection<NoteResponse> Notes { get; } = [];

    [ObservableProperty]
    public partial bool IsRefreshing { get; set; }

    [ObservableProperty]
    public partial string? ErrorMessage { get; set; }

    [RelayCommand]
    private Task EditNoteAsync(long id)
        => Shell.Current.GoToAsync($"{nameof(NoteDetailPage)}?id={id}");

    /// <summary>Ouvre un lien dans le navigateur ("exemple.com" devient "https://exemple.com").</summary>
    [RelayCommand]
    private async Task OpenLinkAsync(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;

        var candidate = url.Contains("://") ? url.Trim() : $"https://{url.Trim()}";

        if (Uri.TryCreate(candidate, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https")
            await Launcher.Default.OpenAsync(uri);
        else
            ErrorMessage = "Ce lien n'est pas valide.";
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsRefreshing = true; 
        _page = 0;
        _hasNextPage = true;
        Notes.Clear();
        await LoadMoreAsync();
        IsRefreshing = false;
    }

    [RelayCommand]
    private async Task LoadMoreAsync()
    {
        if (_isLoading || !_hasNextPage) return;

        _isLoading = true;
        try
        {
            ErrorMessage = null;
            var result = await api.GetNotesAsync(_page + 1, PageSize);

            foreach (var note in result.Items)
                Notes.Add(note);

            _page = result.Page;
            _hasNextPage = result.HasNextPage;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            ErrorMessage = "Impossible de joindre le serveur.";
        }
        finally
        {
            _isLoading = false;
        }
    }
}
