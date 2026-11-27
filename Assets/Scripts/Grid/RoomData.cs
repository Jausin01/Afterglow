using UnityEngine;

public class RoomData
{
    private readonly TileState[,] states;
    private readonly bool[,] coins;

    public int Width { get; private set; }
    public int Height { get; private set; }

    public Vector2Int StartPos { get; set; }
    public Vector2Int ExitPos { get; set; }

    public RoomData(int width, int height)
    {
        Width = width;
        Height = height;
        states = new TileState[Width, Height];
        coins = new bool[Width, Height];
    }

    public bool IsInside(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < Width && pos.y >= 0 && pos.y < Height;
    }

    public TileState GetState(Vector2Int pos)
    {
        if (!IsInside(pos))
        {
            return TileState.Void;
        }

        return states[pos.x, pos.y];
    }

    public void SetState(Vector2Int position, TileState state)
    {
        states[position.x, position.y] = state;
    }

    public bool HasCoin(Vector2Int pos)
    {
        if (!IsInside(pos))
        {
            return false;
        }

        return coins[pos.x, pos.y];
    }

    public void SetCoin(Vector2Int pos, bool hasCoin)
    {
        coins[pos.x,pos.y] = hasCoin;
    }

}
