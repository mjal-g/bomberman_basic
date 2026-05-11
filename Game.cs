using System;
using System.Collections.Generic;
using System.Threading;

public class Game
{
    private Map map;
    private Player player;
    private List<Bomb> bombs = new List<Bomb>();

    public Game()
    {
        map = new Map();
        player = new Player(0, 0);
    }

    public void Run()
    {
        while (true)
        {
            HandleInput();
            Update();
            Draw();

            if (!map.HasBlocks())
            {
                Console.WriteLine("🎉 TÜM BLOKLAR TEMİZLENDİ!");
                break;
            }

            Thread.Sleep(150);
        }
    }

    private void HandleInput()
    {
        if (!Console.KeyAvailable) return;

        var key = Console.ReadKey(true).Key;

        switch (key)
        {
            case ConsoleKey.W: player.Move(0, -1, map); break;
            case ConsoleKey.S: player.Move(0, 1, map); break;
            case ConsoleKey.A: player.Move(-1, 0, map); break;
            case ConsoleKey.D: player.Move(1, 0, map); break;

            case ConsoleKey.Spacebar:
                bombs.Add(new Bomb(player.Position, player.BombPower));
                break;
        }
    }

    private void Update()
{
    for (int i = bombs.Count - 1; i >= 0; i--)
    {
        if (bombs[i].Update(map, player))
            bombs.RemoveAt(i);
    }
}

    private void Draw()
{
    Console.Clear();

    for (int y = 0; y < map.Height; y++)
    {
        for (int x = 0; x < map.Width; x++)
        {
            char tile = map.GetTile(new Vector2(x, y));

            // Player
            if (player.Position.X == x && player.Position.Y == y)
            {
                Console.Write('O');
                continue;
            }

            // Bombalar
            bool bombPrinted = false;
            foreach (var bomb in bombs)
            {
                if (bomb.Position.X == x && bomb.Position.Y == y)
                {
                    Console.Write(bomb.Timer); // 👈 countdown göster
                    bombPrinted = true;
                    break;
                }
            }

            if (bombPrinted) continue;

            Console.Write(tile);
        }
        Console.WriteLine();
    }

    Console.WriteLine($"Bomb Power: {player.BombPower}");
    Console.WriteLine("WASD: Move | SPACE: Bomb");
}
}