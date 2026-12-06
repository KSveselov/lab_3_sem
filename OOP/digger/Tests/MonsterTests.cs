using Avalonia.Input;
using Digger.Architecture;
using NUnit.Framework;

namespace Digger.Tests;

[TestFixture]
public class MonsterTests
{
    [TestCase("MG")]
    [TestCase("MTP")]
    [TestCase("MSP")]
    [TestCase("MMP")]
    public void Turn_WithoutPlayerOrWithBlockedPath_KeepsMonsterInPlace(string map)
    {
        var state = StartGame(map);
        var monster = Game.Map[0, 0];

        RunTurn(state);

        Assert.That(Game.Map[0, 0], Is.SameAs(monster));
    }

    [TestCase("M P", 1, 0)]
    [TestCase("M\n \nP", 0, 1)]
    [TestCase("MT\n P", 0, 1)]
    public void Turn_WithOpenStep_MovesMonsterTowardPlayer(string map, int targetX, int targetY)
    {
        var state = StartGame(map);
        var monster = Game.Map[0, 0];

        RunTurn(state);

        Assert.That(Game.Map[0, 0], Is.Null);
        Assert.That(Game.Map[targetX, targetY], Is.SameAs(monster));
    }

    [Test]
    public void Turn_WhenMonsterReachesPlayer_RemovesPlayerAndEndsGame()
    {
        var state = StartGame("MP");
        var monster = Game.Map[0, 0];

        RunTurn(state);

        Assert.That(Game.Map[1, 0], Is.SameAs(monster));
        Assert.That(Game.IsOver, Is.True);
    }

    [Test]
    public void Turn_WhenMonsterReachesGold_RemovesGoldWithoutScoring()
    {
        var state = StartGame("MGP");
        var monster = Game.Map[0, 0];

        RunTurn(state);

        Assert.That(Game.Map[1, 0], Is.SameAs(monster));
        Assert.That(Game.Scores, Is.Zero);
    }

    [Test]
    public void Turn_WhenSackRestsOnMonster_BothStayInPlace()
    {
        var state = StartGame("S\nM");
        var sack = Game.Map[0, 0];
        var monster = Game.Map[0, 1];

        RunTurn(state);

        Assert.That(Game.Map[0, 0], Is.SameAs(sack));
        Assert.That(Game.Map[0, 1], Is.SameAs(monster));
    }

    [Test]
    public void Turn_WhenFallingSackHitsMonster_RemovesMonsterAndContinuesFalling()
    {
        var state = StartGame("S\n \nM\n ");
        var sack = Game.Map[0, 0];

        RunTurn(state);
        Assert.That(Game.Map[0, 1], Is.SameAs(sack));
        Assert.That(Game.Map[0, 2], Is.TypeOf<Monster>());

        RunTurn(state);
        Assert.That(Game.Map[0, 2], Is.SameAs(sack));

        RunTurn(state);
        Assert.That(Game.Map[0, 3], Is.SameAs(sack));
    }

    [TestCase(Key.None, false)]
    [TestCase(Key.Down, true)]
    public void Turn_WhenMonstersShareDestination_RemovesEveryCreatureInThatCell(Key key, bool playerDies)
    {
        var state = StartGame(" P \nM M\n M ");
        var player = Game.Map[1, 0];
        Game.KeyPressed = key;

        RunTurn(state);

        Assert.That(Game.Map[1, 1], Is.Null);
        Assert.That(Game.Map[0, 1], Is.Null);
        Assert.That(Game.Map[2, 1], Is.Null);
        Assert.That(Game.Map[1, 2], Is.Null);
        Assert.That(Game.IsOver, Is.EqualTo(playerDies));
        Assert.That(Game.Map[1, 0], Is.SameAs(playerDies ? null : player));
    }

    private static GameState StartGame(string map)
    {
        Game.Map = CreatureMapCreator.CreateMap(map);
        Game.KeyPressed = Key.None;
        Game.Scores = 0;
        Game.IsOver = false;
        return new GameState();
    }

    private static void RunTurn(GameState state)
    {
        state.BeginAct();
        state.EndAct();
    }
}
