using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource gpsVoiceSource;
    [SerializeField] private AudioSource sfxSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlayGpsVoice(AudioClip clip, bool interruptCurrent = true)
    {
        if (clip == null || gpsVoiceSource == null)
        {
            return;
        }

        if (!interruptCurrent && gpsVoiceSource.isPlaying)
        {
            return;
        }

        if (interruptCurrent && gpsVoiceSource.isPlaying)
        {
            gpsVoiceSource.Stop();
        }

        gpsVoiceSource.clip = clip;
        gpsVoiceSource.PlayOneShot(clip, 0.85f);
    }

    public void PlaySfx(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null || sfxSource == null)
        {
            return;
        }

        sfxSource.PlayOneShot(clip, volumeScale);
    }
}