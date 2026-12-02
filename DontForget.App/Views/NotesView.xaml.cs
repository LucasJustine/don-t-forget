using DontForget.App.ViewModels;

namespace DontForget.App.Views;

public partial class NotesView : ContentView
{
	public NotesView()
	{
		InitializeComponent();

		// Le BindingContext (NotesViewModel) est hérité de la page parente.
		Loaded += (_, _) =>
		{
			if (BindingContext is NotesViewModel vm && vm.Notes.Count == 0)
				vm.RefreshCommand.Execute(null);
		};
	}
}
