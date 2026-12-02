using DontForget.App.ViewModels;

namespace DontForget.App.Pages;

public partial class NotesPage : ContentPage
{
	public NotesPage(NotesViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}
