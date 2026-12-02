using DontForget.App.ViewModels;

namespace DontForget.App.Pages;

public partial class AddNotePage : ContentPage
{
	public AddNotePage(AddNoteViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}
