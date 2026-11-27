using UnityEngine;

public class RoomSettings
{
    public int Width { get; private set; }
    public int Height { get; private set; }
    public float FillTarget { get; private set; }
    public float DirectBias { get; private set; }
    public float CoinChance { get; private set; }

    public RoomSettings(int width, int height, float fillTarget, float directBias, float coinChance)
    {
        Width = width;
        Height = height;
        FillTarget = Mathf.Clamp01(fillTarget);
        DirectBias = Mathf.Clamp01(directBias);
        CoinChance = Mathf.Clamp01(coinChance);
    }
}
