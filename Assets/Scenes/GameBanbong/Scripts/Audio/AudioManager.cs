using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Volume")]
    [Range(0f, 1f)]
    public float bgmVolume = 1f;

    [Range(0f, 1f)]
    public float sfxVolume = 1f;

    [SerializeField] public AudioClip sfx_SpanwBall;

    [SerializeField] public AudioClip sfx_Vacham;

    [SerializeField] public AudioClip sfx_Victory;

    [SerializeField] public AudioClip sfx_vao;

    private void Awake()
    {

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UpdateVolume();
    }

    public void PlayBGM(AudioClip clip, bool loop = true)
    {
        if (clip == null) return;

        bgmSource.clip = clip;
        bgmSource.loop = loop;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    public void PauseBGM()
    {
        bgmSource.Pause();
    }

    public void ResumeBGM()
    {
        bgmSource.UnPause();
    }


    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || IsMuteVolume()) return;

        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void PlaySFX(AudioClip clip, float volume)
    {
        if (clip == null || IsMuteVolume()) return;

        sfxSource.PlayOneShot(clip, volume * sfxVolume);
    }

    public void SetBGMVolume(float volume)
    {
        bgmVolume = volume;
        bgmSource.volume = bgmVolume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = volume;
    }

    private void UpdateVolume()
    {
        bgmSource.volume = bgmVolume;
    }

    public void PauseAll()
    {
        AudioListener.pause = true;
    }

    public void ResumeAll()
    {
        AudioListener.pause = false;
    }
    public bool IsMuteVolume()
    {
        return AudioListener.pause;
    }
}