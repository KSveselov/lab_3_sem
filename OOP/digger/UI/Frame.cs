using System;
using System.Collections.Generic;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Media.TextFormatting;
using Avalonia.Threading;
using Digger.Architecture;

namespace Digger.UI;

public class Frame : UserControl
{
    private readonly Dictionary<string, Bitmap> bitmaps = new();
    private readonly GameState gameState;
    private readonly List<Key> pressedKeys = [];
    private Key pendingKey;
    private int tickCount;

    public Frame()
    {
        gameState = new GameState();
        var imagesDirectory = new DirectoryInfo("Images");
        foreach (var e in imagesDirectory.GetFiles("*.png"))
            bitmaps[e.Name] = new Bitmap(e.FullName);
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(15) };
        timer.Tick += TimerTick;
        AttachedToVisualTree += (_, _) => timer.Start();
        DetachedFromVisualTree += (_, _) => timer.Stop();
    }

    public override void Render(DrawingContext e)
    {
        var shift = new Vector(0, GameState.ElementSize);
        e.FillRectangle(
            Brushes.Black, new Rect(0, GameState.ElementSize, GameState.ElementSize * Game.MapWidth,
                GameState.ElementSize * Game.MapHeight));
        foreach (var a in gameState.Animations)
            e.DrawImage(bitmaps[a.Creature.GetImageFileName()], new Rect(a.Location + shift,
                new Size(GameState.ElementSize, GameState.ElementSize)));
        var text = Game.IsOver ? "Игра окончена" : Game.Scores.ToString();

        var textLayout = new TextLayout(
	        text,
	        typeface: Typeface.Default,
	        fontSize: 20,
	        foreground: Brushes.Green,
	        textAlignment: TextAlignment.Center,
	        textWrapping: TextWrapping.Wrap,
	        maxWidth: double.PositiveInfinity
        );

        textLayout.Draw(e, new Point(0, 0));
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key is not (Key.Left or Key.Right or Key.Up or Key.Down))
            return;

        if (!pressedKeys.Contains(e.Key))
        {
            pressedKeys.Add(e.Key);
            pendingKey = e.Key;
        }

        e.Handled = true;
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        e.Handled = pressedKeys.Remove(e.Key);
    }

    internal void ClearInput()
    {
        pressedKeys.Clear();
        pendingKey = Key.None;
    }

    private void TimerTick(object? sender, EventArgs args)
    {
        if (tickCount == 0)
        {
            Game.KeyPressed = pendingKey;
            if (Game.KeyPressed == Key.None && pressedKeys.Count > 0)
                Game.KeyPressed = pressedKeys[^1];

            pendingKey = Key.None;
            gameState.BeginAct();
        }

        foreach (var anim in gameState.Animations)
            anim.Location = new Point(anim.Location.X + 4 * anim.Command.DeltaX,
                anim.Location.Y + 4 * anim.Command.DeltaY);

        if (tickCount == 7)
            gameState.EndAct();

        tickCount = (tickCount + 1) % 8;
        InvalidateVisual();
    }
}
