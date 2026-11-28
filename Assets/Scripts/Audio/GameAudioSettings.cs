using System;
using UnityEngine;

public static class GameAudioSettings
{
    private const string MusicKey = "Audio_Music";
    private const string SfxKey = "Audio_Sfx";
    private const float DefaultMusic = 0.7f;
    private const float DefaultSfx = 1f;

    public static event Action Changed;

    public static float MusicVolume
    {
        get { return PlayerPrefs.GetFloat(MusicKey, DefaultMusic); }
    }

    public static float SfxVolume
    {
        get { return PlayerPrefs.GetFloat(SfxKey, DefaultSfx); }
    }

    public static void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat(MusicKey, Mathf.Clamp01(value));
        Changed?.Invoke();
    }

    public static void SetSfxVolume(float value)
    {
        PlayerPrefs.SetFloat(SfxKey, Mathf.Clamp01(value));
        Changed?.Invoke();
    }

    public static void Save()
    {
        PlayerPrefs.Save();
    }
}