public class Player
{
    public Vector2 Position;
    public int BombPower = 1;

    public Player(int x, int y)
    {
        Position = new Vector2(x, y);
    }

    public void Move(int dx, int dy, Map map)
    {
        var newPos = new Vector2(Position.X + dx, Position.Y + dy);

        if (map.IsWalkable(newPos))
        {
            Position = newPos;

            if (map.GetTile(newPos) == 'P')
            {
                BombPower++;
                map.SetTile(newPos, '-');
            }
        }
    }
}