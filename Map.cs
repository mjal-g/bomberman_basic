using System;

public class Map
{
    public int Width = 15;
    public int Height = 10;
    private char[,] grid;

    public Map()
    {
        grid = new char[Width, Height];

        var rand = new Random();

        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                grid[x, y] = rand.Next(3) == 0 ? '+' : '-';
            }
        }

        grid[0, 0] = '-';
    }

    public bool IsInside(Vector2 pos)
    {
        return pos.X >= 0 && pos.X < Width && pos.Y >= 0 && pos.Y < Height;
    }

    public bool IsWalkable(Vector2 pos)
    {
        if (!IsInside(pos)) return false;
        return grid[pos.X, pos.Y] != '+';
    }

    public char GetTile(Vector2 pos)
    {
        return grid[pos.X, pos.Y];
    }

    public void SetTile(Vector2 pos, char value)
    {
        grid[pos.X, pos.Y] = value;
    }

    public bool HasBlocks()
    {
        foreach (var tile in grid)
            if (tile == '+') return true;

        return false;
    }

    public void Draw(Player player)
    {
        Console.Clear();

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (player.Position.X == x && player.Position.Y == y)
                    Console.Write('O');
                else
                    Console.Write(grid[x, y]);
            }
            Console.WriteLine();
        }
    }
}