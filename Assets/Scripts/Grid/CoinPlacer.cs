using UnityEngine;

public class CoinPlacer
{
    public void Place(RoomData room, float coinChance)
    {
        for (int x = 0; x < room.Width; x++)
        {
            for (int y = 0; y < room.Height; y++)
            {
                Vector2Int position = new Vector2Int(x, y);

                if (CanHoldCoin(room, position) && Random.value < coinChance)
                {
                    room.SetCoin(position, true);
                }
            }
        }
    }

    private bool CanHoldCoin(RoomData room, Vector2Int position)
    {
        return room.GetState(position) == TileState.Active && position != room.StartPos;
    }
}
