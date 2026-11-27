using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private int pointsPerTile = 10;
    [SerializeField] private int pointsPerCoin = 50;

    public int Score { get; private set; }

    public event Action<int> ScoreChanged;

    private void OnEnable()
    {
        player.Stepped += OnStepped;
        player.CoinCollected += OnCoinCollected;
    }

    private void OnDisable()
    {
        player.Stepped -= OnStepped;
        player.CoinCollected -= OnCoinCollected;
    }

    public void ResetScore()
    {
        Score = 0;
        ScoreChanged?.Invoke(Score);
    }

    private void OnStepped(Tile tile)
    {
        AddPoints(pointsPerTile);
    }

    private void OnCoinCollected()
    {
        AddPoints(pointsPerCoin);
    }

    private void AddPoints(int amount)
    {
        Score += amount;
        ScoreChanged?.Invoke(Score);
    }
}
