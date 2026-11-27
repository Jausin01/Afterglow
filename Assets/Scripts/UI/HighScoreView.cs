using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HighScoreView : MonoBehaviour
{
    [SerializeField] private HighScoreManager highScoreManager;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text[] rows;
    [SerializeField] private Button openButton;
    [SerializeField] private Button closeButton;

    private void Awake()
    {
        panel.SetActive(false);
    }

    private void OnEnable()
    {
        openButton.onClick.AddListener(Show);
        closeButton.onClick.AddListener(Hide);
    }

    private void OnDisable()
    {
        openButton.onClick.RemoveListener(Show);
        closeButton.onClick.RemoveListener(Hide);
    }

    private void Show()
    {
        Fill();
        panel.SetActive(true);
    }

    private void Hide()
    {
        panel.SetActive(false);
    }

    private void Fill()
    {
        IReadOnlyList<int> scores = highScoreManager.Scores;

        for (int i = 0; i < rows.Length; i++)
        {
            string value = "---";

            if (i < scores.Count)
            {
                value = scores[i].ToString();
            }

            rows[i].text = (i + 1) + ". " + value;
        }
    }
}