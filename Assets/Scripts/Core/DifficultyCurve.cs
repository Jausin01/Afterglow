using UnityEngine;

public class DifficultyCurve
{
    private const int StartWidth = 4;
    private const int MaxWidth = 7;
    private const int RoomsPerWidthStep = 3;

    private const int StartHeight = 6;
    private const int MaxHeight = 12;
    private const int RoomsPerHeightStep = 2;

    private const float StartFill = 0.5f;
    private const float MaxFill = 0.9f;
    private const float FillPerRoom = 0.03f;

    private const float StartDirectBias = 0.8f;
    private const float MinDirectBias = 0.2f;
    private const float DirectBiasLossPerRoom = 0.04f;

    private const float CoinChance = 0.1f;

    public RoomSettings GetSettings(int roomIndex)
    {
        int width = Mathf.Min(StartWidth + roomIndex / RoomsPerWidthStep, MaxWidth);
        int height = Mathf.Min(StartHeight + roomIndex / RoomsPerHeightStep, MaxHeight);
        float fill = Mathf.Min(StartFill + roomIndex * FillPerRoom, MaxFill);
        float directBias = Mathf.Max(StartDirectBias - roomIndex * DirectBiasLossPerRoom, MinDirectBias);

        return new RoomSettings(width, height, fill, directBias, CoinChance);
    }

}
