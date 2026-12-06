using Avalonia.Input;
using Digger.Architecture;
using NUnit.Framework;

namespace Digger.Tests;

[TestFixture]
public class GoldTests
{
    [Test]
    public void Turn_WhenGoldHasEmptyCellBelow_StaysAndGivesPointsOnPickup()
    {
        Game.Map = CreatureMapCreator.CreateMap("PG\n  ");
        Game.Scores = 0;
        Game.KeyPressed = Key.None;
        var player = Game.Map[0, 0];
        var gold = Game.Map[1, 0];
        var state = new GameState();

        state.BeginAct();
        state.EndAct();

        Assert.That(Game.Map[1, 0], Is.SameAs(gold));
        Assert.That(Game.Map[1, 1], Is.Null);
        Assert.That(Game.Scores, Is.Zero);

        Game.KeyPressed = Key.Right;
        state.BeginAct();
        state.EndAct();

        Assert.That(Game.Map[1, 0], Is.SameAs(player));
        Assert.That(Game.Scores, Is.EqualTo(10));

        state.BeginAct();
        state.EndAct();

        Assert.That(Game.Scores, Is.EqualTo(10));
    }
}
