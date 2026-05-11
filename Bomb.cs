using System;

public class Bomb
{
    public Vector2 Position;
    public int Power;

    private DateTime explodeTime;

    public int Timer
    {
        get
        {
            var remaining = (int)(explodeTime - DateTime.Now).TotalSeconds;
            return remaining < 0 ? 0 : remaining;
        }
    }

    public Bomb(Vector2 pos, int power)
    {
        Position = pos;
        Power = power;

        explodeTime = DateTime.Now.AddSeconds(2); // ⏱️ 2 saniye
    }

    public bool Update(Map map, Player player)
    {
        if (DateTime.Now >= explodeTime)
        {
            Explode(map, player);
            return true;
        }

        return false;
    }

    private void Explode(Map map, Player player)
    {
        var directions = new[]
        {
            new Vector2(0,0),
            new Vector2(1,0),
            new Vector2(-1,0),
            new Vector2(0,1),
            new Vector2(0,-1)
        };

        Random rand = new Random();

        foreach (var dir in directions)
        {
            for (int i = 0; i <= Power; i++)
            {
                var pos = new Vector2(
                    Position.X + dir.X * i,
                    Position.Y + dir.Y * i
                );

                if (!map.IsInside(pos)) break;

                if (map.GetTile(pos) == '+')
                {
                    map.SetTile(pos, rand.Next(5) == 0 ? 'P' : '-');
                }

                // 💀 player ölümü
                if (player.Position.X == pos.X && player.Position.Y == pos.Y)
                {
                    Console.Clear();
                    Console.WriteLine("💀 Kendini patlattın!");
                    Environment.Exit(0);
                }
            }
        }
    }
}