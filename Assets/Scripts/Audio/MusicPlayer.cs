using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    [Serializable]
    private struct SceneTrack
    {
        public string sceneName;
        public AudioClip clip;
    }

    [SerializeField] private SceneTrack[] tracks;

    private static MusicPlayer instance;

    private AudioSource source;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        source.volume = GameAudioSettings.MusicVolume;
    }

    private void OnEnable()
    {
        if (instance != this)
        {
            return;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
        GameAudioSettings.Changed += OnSettingsChanged;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        GameAudioSettings.Changed -= OnSettingsChanged;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AudioClip clip = FindClip(scene.name);

        if (clip == null || clip == source.clip)
        {
            return;
        }

        source.clip = clip;
        source.Play();
    }

    private void OnSettingsChanged()
    {
        source.volume = GameAudioSettings.MusicVolume;
    }

    private AudioClip FindClip(string sceneName)
    {
        for (int i = 0; i < tracks.Length; i++)
        {
            if (tracks[i].sceneName == sceneName)
            {
                return tracks[i].clip;
            }
        }

        return null;
    }

    public static void Save()
    {
        PlayerPrefs.Save();
    }
}