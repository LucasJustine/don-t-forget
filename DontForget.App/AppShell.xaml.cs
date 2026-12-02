using DontForget.App.Pages;

namespace DontForget.App;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(NoteDetailPage), typeof(NoteDetailPage));
	}
}
