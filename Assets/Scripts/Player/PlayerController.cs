using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private SwipeInput swipeInput;
    [SerializeField] private RoomView roomView;
    [SerializeField] private float moveSpeed = 12f;

    public event Action<Tile> Stepped;
    public event Action CoinCollected;
    public event Action ReachedExit;
    public event Action Died;

    public Vector2Int Facing { get; private set; } = Vector2Int.up;
    private Vector2Int gridPos;
    private bool isActive;
    private Vector3 targetPosition;

    public bool IsMoving
    {
        get { return (transform.position - targetPosition).sqrMagnitude > 0.0001f; }
    }
    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
    }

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
        targetPosition = roomView.GetWorldPos(gridPos);
        transform.position = targetPosition;
        Facing = Vector2Int.up;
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

        MoveTo(target, direction);
    }

    private void MoveTo(Tile target, Vector2Int direction)
    {
        roomView.GetTile(gridPos).Burn();

        gridPos = target.GridPos;
        targetPosition = roomView.GetWorldPos(gridPos);
        Facing = direction;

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
