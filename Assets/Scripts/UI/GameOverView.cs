using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverView : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject newRecordLabel;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;

    private void OnEnable()
    {
        gameManager.GameOver += Show;
        restartButton.onClick.AddListener(OnRestartClicked);
        menuButton.onClick.AddListener(OnMenuClicked);
    }

    private void OnDisable()
    {
        gameManager.GameOver -= Show;
        restartButton.onClick.RemoveListener(OnRestartClicked);
        menuButton.onClick.RemoveListener(OnMenuClicked);
    }

    private void Show(int score, bool isNewRecord)
    {
        scoreText.text = score.ToString();
        newRecordLabel.SetActive(isNewRecord);
        panel.SetActive(true);
    }

    private void OnRestartClicked()
    {
        panel.SetActive(false);
        gameManager.StartRun();
    }

    private void OnMenuClicked()
    {
        SceneLoader.LoadMenu();
    }
}
