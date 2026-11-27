using TMPro;
using UnityEngine;

public class ScoreView : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private TMP_Text scoreText;

    private void OnEnable()
    {
        scoreManager.ScoreChanged += Refresh;
        Refresh(scoreManager.Score);
    }

    private void OnDisable()
    {
        scoreManager.ScoreChanged -= Refresh;
    }

    private void Refresh(int score)
    {
        scoreText.text = score.ToString();
    }
}
