using System;
using System.Net.Http;
using Avalonia.Input;
using Digger.Architecture;

namespace Digger;

//Напишите здесь классы Player, Terrain и другие.

public class Terrain : ICreature
{
    public string GetImageFileName()
    {
        return "Terrain.png";
    }

    public int GetDrawingPriority()
    {
        return 1;
    }

    public CreatureCommand Act(int x, int Y)
    {
        return new CreatureCommand
        {
            DeltaX = 0,
            DeltaY = 0,
            TransformTo = null
        };
    }

    public bool DeadInConflict(ICreature conflictedObject)
    {
        return conflictedObject is Player;
    }
}

public class Player : ICreature
{
    public string GetImageFileName()
    {
        return "Digger.png";
    }

    public int GetDrawingPriority()
    {
        return 0;
    }

    public CreatureCommand Act(int x, int y)
    {
        var (deltaX, deltaY) = Game.KeyPressed switch
        {
            Key.Left => (-1, 0),
            Key.Right => (1, 0),
            Key.Up => (0, -1),
            Key.Down => (0, 1),
            _ => (0, 0)
        };

        var targetX = x + deltaX;
        var targetY = y + deltaY;

        if (targetX < 0 || targetX >= Game.MapWidth || targetY < 0 || targetY >= Game.MapHeight)
            return new CreatureCommand();

        if (Game.Map[targetX, targetY] is Sack sack && (deltaY != -1 || !sack.IsFalling))
            return new CreatureCommand();

        return new CreatureCommand
        {
            DeltaX = deltaX,
            DeltaY = deltaY
        };
    }

    public bool DeadInConflict(ICreature conflictedObject)
    {
        if (conflictedObject is not (Sack or Monster))
            return false;

        Game.IsOver = true;
        return true;
    }
}

public class Sack : ICreature
{
    private int fallDistance;

    internal bool IsFalling => fallDistance > 0;

    public string GetImageFileName()
    {
        return "Sack.png";
    }

    public int GetDrawingPriority()
    {
        return 1;
    }

    public CreatureCommand Act(int x, int y)
    {
        var nextY = y + 1;
        var atBottom = nextY >= Game.MapHeight;
        var below = atBottom ? null : Game.Map[x, nextY];

        if (!atBottom && (below is null || (IsFalling && below is Player or Monster)))
        {
            fallDistance++;
            return new CreatureCommand { DeltaY = 1 };
        }

        var turnsIntoGold = fallDistance > 1 && (atBottom || below is Terrain or Sack or Gold);
        fallDistance = 0;
        return turnsIntoGold
            ? new CreatureCommand { TransformTo = new Gold() }
            : new CreatureCommand();
    }

    public bool DeadInConflict(ICreature conflictedObject)
    {
        return false;
    }
}

public class Gold : ICreature
{
    public string GetImageFileName()
    {
        return "Gold.png";
    }

    public int GetDrawingPriority()
    {
        return 1;
    }

    public CreatureCommand Act(int x, int y)
    {
        return new CreatureCommand();
    }

    public bool DeadInConflict(ICreature conflictedObject)
    {
        if (conflictedObject is Player)
            Game.Scores += 10;

        return conflictedObject is Player or Monster;
    }
}

public class Monster : ICreature
{
    public string GetImageFileName()
    {
        return "Monster.png";
    }

    public int GetDrawingPriority()
    {
        return 1;
    }

    public CreatureCommand Act(int x, int y)
    {
        for (var playerX = 0; playerX < Game.MapWidth; playerX++)
        {
            for (var playerY = 0; playerY < Game.MapHeight; playerY++)
            {
                if (Game.Map[playerX, playerY] is not Player)
                    continue;

                var deltaX = Math.Sign(playerX - x);
                if (deltaX != 0 && CanEnter(x + deltaX, y))
                    return new CreatureCommand { DeltaX = deltaX };

                var deltaY = Math.Sign(playerY - y);
                if (deltaY != 0 && CanEnter(x, y + deltaY))
                    return new CreatureCommand { DeltaY = deltaY };

                return new CreatureCommand();
            }
        }
        return new CreatureCommand();
    }

    public bool DeadInConflict(ICreature conflictedObject)
    {
        return conflictedObject is Monster or Sack { IsFalling: true };
    }

    private static bool CanEnter(int x, int y)
    {
        return Game.Map[x, y] is not (Terrain or Sack or Monster);
    }
}
