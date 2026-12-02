namespace DontForget.App.Controls;

public class LinkLabel : Label
{
	public LinkLabel()
	{
		var pointer = new PointerGestureRecognizer();
		pointer.PointerEntered += (_, _) => Opacity = 0.65;
		pointer.PointerExited += (_, _) => Opacity = 1;
		GestureRecognizers.Add(pointer);
	}
}
