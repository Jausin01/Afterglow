using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SfxPlayer : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private AudioClip coinClip;
    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip loseClip;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
    }

    private void OnEnable()
    {
        player.CoinCollected += OnCoinCollected;
        player.ReachedExit += OnReachedExit;
        player.Died += OnDied;
    }

    private void OnDisable()
    {
        player.CoinCollected -= OnCoinCollected;
        player.ReachedExit -= OnReachedExit;
        player.Died -= OnDied;
    }

    private void OnCoinCollected()
    {
        Play(coinClip);
    }

    private void OnReachedExit()
    {
        Play(winClip);
    }

    private void OnDied()
    {
        Play(loseClip);
    }

    private void Play(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        source.PlayOneShot(clip, GameAudioSettings.SfxVolume);
    }

    public static void Save()
    {
        PlayerPrefs.Save();
    }

}