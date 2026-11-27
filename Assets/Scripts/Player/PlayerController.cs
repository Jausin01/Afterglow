using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private SwipeInput swipeInput;
    [SerializeField] private RoomView roomView;

    public event Action<Tile> Stepped;
    public event Action CoinCollected;
    public event Action ReachedExit;
    public event Action Died;

    private Vector2Int gridPos;
    private bool isActive;

    private void OnEnable()
    {
        swipeInput.Swiped += OnSwiped;
    }

    private void OnDisable()
    {
        swipeInput.Swiped -= OnSwiped;
    }

    public void Spawn(RoomData room)
    {
        gridPos = room.StartPos;
        transform.position = roomView.GetWorldPos(gridPos);
        isActive = true;
    }

    private void OnSwiped(Vector2Int direction)
    {
        if (!isActive)
        {
            return;
        }

        Tile target = roomView.GetTile(gridPos + direction);

        if (target == null || target.IsBlocked)
        {
            return;
        }

        MoveTo(target);
    }

    private void MoveTo(Tile target)
    {
        roomView.GetTile(gridPos).Burn();

        gridPos = target.GridPos;
        transform.position = roomView.GetWorldPos(gridPos);

        ResolveTile(target);
    }

    private void ResolveTile(Tile tile)
    {
        if (tile.IsDeadly)
        {
            isActive = false;
            Died?.Invoke();
            return;
        }

        if (tile.CollectCoin())
        {
            CoinCollected?.Invoke();
        }

        if (tile.State == TileState.Exit)
        {
            isActive = false;
            ReachedExit?.Invoke();
            return;
        }

        Stepped?.Invoke(tile);
    }


}
