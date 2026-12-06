using System.Threading.Tasks;
using Avalonia.Headless;
using Avalonia.Headless.NUnit;
using Avalonia.Input;
using Digger.Architecture;
using Digger.UI;
using NUnit.Framework;

namespace Digger.Tests;

[TestFixture]
public class PlayerMovementTests
{
    [TestCase(Key.Left, 0, 1)]
    [TestCase(Key.Right, 2, 1)]
    [TestCase(Key.Up, 1, 0)]
    [TestCase(Key.Down, 1, 2)]
    public void Turn_WhenArrowHeld_MovesIntoTerrainAndStopsAtEdge(Key key, int targetX, int targetY)
    {
        Game.Map = CreatureMapCreator.CreateMap("TTT\nTPT\nTTT");
        var player = Game.Map[1, 1];
        var state = new GameState();
        Game.KeyPressed = key;

        state.BeginAct();
        state.EndAct();

        Assert.That(Game.Map[targetX, targetY], Is.SameAs(player));
        Assert.That(Game.Map[1, 1], Is.Null);

        state.BeginAct();
        state.EndAct();

        Assert.That(Game.Map[targetX, targetY], Is.SameAs(player));
    }

    [TestCase(Key.None)]
    [TestCase(Key.Space)]
    public void Turn_WithoutArrow_KeepsPlayerInPlace(Key key)
    {
        Game.CreateMap();
        var player = Game.Map[2, 1];
        Assert.That(player, Is.TypeOf<Player>());
        var state = new GameState();
        Game.KeyPressed = key;

        state.BeginAct();
        state.EndAct();

        Assert.That(Game.Map[2, 1], Is.SameAs(player));
    }

    [AvaloniaTest]
    public async Task Window_WhenArrowIsTapped_MovesPlayerOneCell()
    {
        Game.CreateMap();
        Game.KeyPressed = Key.None;
        var player = Game.Map[2, 1];
        var window = new MainWindow();
        window.Show();
        try
        {
            window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);

            for (var attempt = 0; attempt < 100 && Game.Map[3, 1] != player; attempt++)
                await Task.Delay(20);

            Assert.That(Game.Map[3, 1], Is.SameAs(player));
        }
        finally
        {
            window.Close();
        }
    }
}
