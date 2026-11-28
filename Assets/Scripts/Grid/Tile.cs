using UnityEngine;

[RequireComponent (typeof(SpriteRenderer))]
public class Tile : MonoBehaviour
{
    [SerializeField] private GameObject coinObj;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite usedSprite;
    [SerializeField] private Sprite exitSprite;

    private SpriteRenderer spriteRenderer;
    private Color activeColor = Color.white;
    private Color usedColor = Color.black;
    private Color exitColor = Color.gold;

    public Vector2Int GridPos {  get; private set; }
    public TileState State { get; private set; }
    public bool HasCoin { get; private set; }
    public bool IsBlocked => State == TileState.Void;
    public bool IsDeadly => State == TileState.Used;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer> ();
    }

    public void Initialize(Vector2Int gridPos, TileState state, bool hasCoin)
    {
        GridPos = gridPos;
        State = state;
        HasCoin = hasCoin;
        Refresh();
    }

    public void SetColors(Color active, Color used, Color exit)
    {
        activeColor = active;
        usedColor = used;
        exitColor = exit;
        Refresh();
    }

    public void SetActiveSprite(Sprite sprite)
    {
        if (sprite == null)
        {
            return;
        }

        activeSprite = sprite;
        Refresh();
    }

    public void Burn()
    {
        if (State != TileState.Active) return;

        State = TileState.Used;
        Refresh();
    }

    public bool CollectCoin()
    {
        if (!HasCoin) return false;

        HasCoin = false;
        Refresh();
        return true;
    }

    public void Refresh()
    {
        spriteRenderer.enabled = State != TileState.Void;
        Sprite stateSprite = GetStateSprite();
        if (stateSprite != null) spriteRenderer.sprite = stateSprite;
        spriteRenderer.color = GetStateColor();

        if (coinObj != null)
        {
            coinObj.SetActive(HasCoin);
        }
    }

    private Sprite GetStateSprite()
    {
        switch (State)
        {
            case TileState.Active:
                return activeSprite;
            case TileState.Used:
                return usedSprite;
            case TileState.Exit:
                return exitSprite;
            default:
                return null;
        }
    }

    private Color GetStateColor()
    {
        switch (State)
        {
            case TileState.Active:
                return activeColor;
            case TileState.Used:
                return usedColor;
            case TileState.Exit:
                return exitColor;
            default:
                return Color.clear;
        }
    }

}
