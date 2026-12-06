using System;
using Avalonia.Input;
using Digger.Architecture;
using NUnit.Framework;

namespace Digger.Tests;

[TestFixture]
public class SackTests
{
    [TestCase("S")]
    [TestCase("S\nT")]
    [TestCase("S\nS")]
    [TestCase("S\nP")]
    public void Turn_WhenSackIsSupportedOrAtBottom_StaysInPlace(string map)
    {
        Game.Map = CreatureMapCreator.CreateMap(map);
        Game.KeyPressed = Key.None;
        var sack = Game.Map[0, 0];
        var support = Game.MapHeight > 1 ? Game.Map[0, 1] : null;

        RunTurn(new GameState());

        Assert.That(Game.Map[0, 0], Is.SameAs(sack));
        if (support != null)
            Assert.That(Game.Map[0, 1], Is.SameAs(support));
    }

    [Test]
    public void Turn_WhenSackFallsOnPlayer_ContinuesFallingBeforeTurningIntoGold()
    {
        Game.Map = CreatureMapCreator.CreateMap("S\n \nP\n \nT");
        Game.KeyPressed = Key.None;
        var sack = Game.Map[0, 0];
        var state = new GameState();

        RunTurn(state);

        Assert.That(Game.Map[0, 1], Is.SameAs(sack));
        Assert.That(Game.Map[0, 2], Is.TypeOf<Player>());

        RunTurn(state);

        Assert.That(Game.Map[0, 1], Is.Null);
        Assert.That(Game.Map[0, 2], Is.SameAs(sack));

        RunTurn(state);
        Assert.That(Game.Map[0, 3], Is.SameAs(sack));

        RunTurn(state);
        Assert.That(Game.Map[0, 3], Is.TypeOf<Gold>());
        Assert.That(Game.Map[0, 4], Is.TypeOf<Terrain>());
    }

    [Test]
    public void Turn_OnStartingMap_WhenSackHitsPlayer_SetsGameOver()
    {
        Game.CreateMap();
        var sack = Game.Map[1, 0];
        var player = Game.Map[2, 1];
        var state = new GameState();

        Game.KeyPressed = Key.Left;
        RunTurn(state);

        Game.KeyPressed = Key.Down;
        RunTurn(state);
        Assert.That(Game.Map[1, 2], Is.SameAs(player));

        Game.KeyPressed = Key.None;
        RunTurn(state);
        Assert.That(Game.Map[1, 1], Is.SameAs(sack));
        Assert.That(Game.IsOver, Is.False);

        RunTurn(state);
        Assert.That(Game.Map[1, 2], Is.SameAs(sack));
        Assert.That(Game.IsOver, Is.True);
    }

    [TestCase("PS\n T", 0)]
    [TestCase("PS\n  \n T", 1)]
    public void Turn_WhenPlayerMovesSidewaysIntoSack_StaysInPlace(string map, int sackY)
    {
        Game.Map = CreatureMapCreator.CreateMap(map);
        Game.KeyPressed = Key.Right;
        var player = Game.Map[0, 0];
        var sack = Game.Map[1, 0];

        RunTurn(new GameState());

        Assert.That(Game.Map[0, 0], Is.SameAs(player));
        Assert.That(Game.Map[1, sackY], Is.SameAs(sack));
    }

    [Test]
    public void Turn_WhenPlayerMovesUpIntoFallingSack_SwapsTheirCells()
    {
        Game.Map = CreatureMapCreator.CreateMap("S\n \nP");
        Game.KeyPressed = Key.None;
        var sack = Game.Map[0, 0];
        var player = Game.Map[0, 2];
        var state = new GameState();
        RunTurn(state);

        Game.KeyPressed = Key.Up;
        RunTurn(state);

        Assert.That(Game.Map[0, 1], Is.SameAs(player));
        Assert.That(Game.Map[0, 2], Is.SameAs(sack));
    }

    [TestCase("S\n ", 1, typeof(Sack))]
    [TestCase("S\n \nT", 1, typeof(Sack))]
    [TestCase("S\n \n \nT", 2, typeof(Gold))]
    [TestCase("S\n \n \nS", 2, typeof(Gold))]
    [TestCase("S\n \n \nG", 2, typeof(Gold))]
    [TestCase("S\n \n ", 2, typeof(Gold))]
    public void Turn_WhenSackLands_UsesFallDistanceToDetermineResult(string map, int distance, Type expectedType)
    {
        Game.Map = CreatureMapCreator.CreateMap(map);
        Game.KeyPressed = Key.None;
        var sack = Game.Map[0, 0];
        var state = new GameState();

        for (var y = 1; y <= distance; y++)
        {
            RunTurn(state);
            Assert.That(Game.Map[0, y], Is.SameAs(sack));
        }

        RunTurn(state);

        Assert.That(Game.Map[0, distance], Is.TypeOf(expectedType));
    }

    private static void RunTurn(GameState state)
    {
        state.BeginAct();
        state.EndAct();
    }
}
