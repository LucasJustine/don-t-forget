using DontForget.App.ViewModels;

namespace DontForget.App.Pages;

public partial class NoteDetailPage : ContentPage
{
	public NoteDetailPage(EditNoteViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}
