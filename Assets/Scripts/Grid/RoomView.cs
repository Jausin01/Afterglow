using UnityEngine;
using System;

public class RoomView : MonoBehaviour
{
    [SerializeField] private Tile tilePrefab;
    [SerializeField] private float tileSize = 1f;

    private Tile[,] tiles;
    private int roomWidth;
    private int roomHeight;

    public event Action Built;
    public Bounds WorldBounds { get; private set; }

    public void Build(RoomData room, RoomPalete pallete)
    {
        Clear();

        roomWidth = room.Width;
        roomHeight = room.Height;
        tiles = new Tile[roomWidth, roomHeight];

        for (int x = 0; x < roomWidth; ++x)
        {
            for (int y = 0; y < roomHeight; ++y)
            {
                Vector2Int pos = new Vector2Int(x, y);
                TileState state = room.GetState(pos);
                if (state == TileState.Void) continue;

                tiles[x, y] = CreateTile(room, pallete, pos, state);

            }
        }
        WorldBounds = new Bounds(transform.position, new Vector3(roomWidth * tileSize, roomHeight * tileSize, 0f));
        Built?.Invoke();
    }


    public Tile GetTile(Vector2Int pos)
    {
        if (tiles == null) return null;

        if (pos.x < 0 || pos.x >= roomWidth) return null; 
        if (pos.y < 0 || pos.y >= roomHeight) return null;

        return tiles[pos.x, pos.y];
    }


    public Vector3 GetWorldPos(Vector2Int pos)
    {
        float offsetX = (pos.x - (roomWidth - 1) / 2f) * tileSize;
        float offsetY = (pos.y - (roomHeight - 1) / 2f) * tileSize;

        return transform.position + new Vector3(offsetX, offsetY, 0f);
    }


    public void Clear()
    {
        if (tiles == null) return;

        for (int x = 0; x < roomWidth; ++x)
        {
            for (int y = 0; y < roomHeight; ++y)
            {
                if (tiles[x, y] != null)
                {
                    Destroy(tiles[x, y].gameObject);
                }
            }
        }

        tiles = null;
    }

    private Tile CreateTile(RoomData room, RoomPalete pallete, Vector2Int pos, TileState state)
    {
        Tile tile = Instantiate(tilePrefab, transform);
        tile.transform.position = GetWorldPos(pos);
        tile.Initialize(pos, state, room.HasCoin(pos));
        tile.SetActiveSprite(pallete.GetRandomActiveSprite());
        Color activeColor = pallete.GetRandomActiveColor();

        if (pos == room.StartPos)
        {
            activeColor = pallete.StartColor;
        }

        tile.SetColors(activeColor, pallete.UsedColor, pallete.ExitColor);

        return tile;

    }

}
