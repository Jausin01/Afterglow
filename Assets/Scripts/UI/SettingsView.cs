using UnityEngine;
using UnityEngine.UI;

public class SettingsView : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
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
        musicSlider.onValueChanged.AddListener(OnMusicChanged);
        sfxSlider.onValueChanged.AddListener(OnSfxChanged);
    }

    private void OnDisable()
    {
        openButton.onClick.RemoveListener(Show);
        closeButton.onClick.RemoveListener(Hide);
        musicSlider.onValueChanged.RemoveListener(OnMusicChanged);
        sfxSlider.onValueChanged.RemoveListener(OnSfxChanged);
    }

    private void Show()
    {
        musicSlider.SetValueWithoutNotify(GameAudioSettings.MusicVolume);
        sfxSlider.SetValueWithoutNotify(GameAudioSettings.SfxVolume);
        panel.SetActive(true);
    }

    private void Hide()
    {
        GameAudioSettings.Save();
        panel.SetActive(false);
    }

    private void OnMusicChanged(float value)
    {
        GameAudioSettings.SetMusicVolume(value);
    }

    private void OnSfxChanged(float value)
    {
        GameAudioSettings.SetSfxVolume(value);
    }
}