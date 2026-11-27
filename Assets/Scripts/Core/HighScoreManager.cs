using System.Collections.Generic;
using UnityEngine;
using System;

public class HighScoreManager : MonoBehaviour
{
    private const int MaxEntries = 5;
    private const string KeyPrefix = "HighScore_";

    private readonly List<int> scores = new List<int>();

    public IReadOnlyList<int> Scores => scores;

    public int Best
    {
        get
        {
            if (scores.Count > 0)
            {
                return scores[0];
            }

            return 0;
        }
    }

    public event Action Changed;

    private void Awake()
    {
        Load();
    }

    public bool Submit(int score)
    {
        if (!Qualifies(score))
        {
            return false;
        }

        scores.Add(score);
        scores.Sort(CompareDescending);
        TrimToMax();

        Save();
        Changed?.Invoke();
        return true;
    }

    private void ClearSavedScores()
    {
        scores.Clear();
        Save();
        Changed?.Invoke();
    }

    private bool Qualifies(int score)
    {
        if (score <= 0)
        {
            return false;
        }

        if (scores.Count < MaxEntries)
        {
            return true;
        }

        return score > scores[scores.Count - 1];
    }

    private void TrimToMax()
    {
        if (scores.Count > MaxEntries)
        {
            scores.RemoveRange(MaxEntries, scores.Count - MaxEntries);
        }
    }

    private int CompareDescending(int a, int b)
    {
        return b.CompareTo(a);
    }

    private void Load()
    {
        scores.Clear();

        for (int i = 0; i < MaxEntries; i++)
        {
            int value = PlayerPrefs.GetInt(KeyPrefix + i, 0);

            if (value > 0)
            {
                scores.Add(value);
            }
        }

        scores.Sort(CompareDescending);
    }

    private void Save()
    {
        for (int i = 0; i < MaxEntries; i++)
        {
            int value = 0;

            if (i < scores.Count)
            {
                value = scores[i];
            }

            PlayerPrefs.SetInt(KeyPrefix + i, value);
        }

        PlayerPrefs.Save();
    }
}
