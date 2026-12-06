using Avalonia;
using Avalonia.Controls;
using Digger.Architecture;

namespace Digger.UI;

public partial class MainWindow : Window
{
	public MainWindow()
	{
		ClientSize = new Size(Game.MapWidth * GameState.ElementSize, 
			(Game.MapHeight + 1) * GameState.ElementSize);
		InitializeComponent();
		Opened += (_, _) => GameFrame.Focus();
		Deactivated += (_, _) => GameFrame.ClearInput();
	}
}
