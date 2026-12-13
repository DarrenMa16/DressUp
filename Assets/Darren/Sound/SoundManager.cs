using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("BG Music")]
    [SerializeField] private AudioClip snd_DressupMusic;
    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 0.7f;

    [Header("SFX")]
    [SerializeField] private AudioClip snd_ButtonPress;
    [Range(0f, 1f)]
    [SerializeField] private float buttonVolume = 0.4f;
    [SerializeField] private AudioClip snd_EquipItem;
    [Range(0f, 1f)]
    [SerializeField] private float equipVolume = 0.4f;
    [SerializeField] private AudioClip snd_GoodScore;
    [Range(0f, 1f)]
    [SerializeField] private float goodScoreVolume = 0.4f;
    [SerializeField] private AudioClip snd_BadScore;
    [Range(0f, 1f)]
    [SerializeField] private float badScoreVolume = 0.4f;

    [Header("Music Settings")]
    [SerializeField] private float normalVolume = 0.7f;
    [SerializeField] private float loweredVolume = 0.1f;
    [SerializeField] private float fadeDuration = 0.3f;

    private Coroutine volumeCoroutine;

    private AudioSource musicSource;

    void Awake()
    {
        //Only one SoundManager in the scene
        if(Instance != null && Instance != this)
        {
            if(Instance.snd_ButtonPress == null)
            {
                Instance.snd_ButtonPress = snd_ButtonPress;
            }
            if(Instance.snd_EquipItem == null)
            {
                Instance.snd_EquipItem = snd_EquipItem;
            }
            if(Instance.snd_GoodScore == null)
            {
                Instance.snd_GoodScore = snd_GoodScore;
            }
            if(Instance.snd_BadScore == null)
            {
                Instance.snd_BadScore = snd_BadScore;
            }

            // default
            Instance.PlayMusic(snd_DressupMusic);

            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        //Ref AudioSource
        musicSource = GetComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.volume = musicVolume;

        PlayMusic(snd_DressupMusic);
    }

    public void PlayMusic(AudioClip clip)
    {
        if(clip == null) return;

        if(musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        musicSource.volume = musicVolume;
    }

    //Play Specific Sounds
    public void PlayButtonPress()
    {
        // musicSource.PlayOneShot(snd_ButtonPress);
        // musicSource.volume = buttonVolume;

        musicSource.PlayOneShot(snd_ButtonPress, buttonVolume);

    }
    public void PlayEquipItem()
    {
        musicSource.PlayOneShot(snd_EquipItem, equipVolume);
    }

    public void PlayGoodScore()
    {
        musicSource.PlayOneShot(snd_GoodScore, goodScoreVolume);

        if(volumeCoroutine != null)
            StopCoroutine(volumeCoroutine);

        volumeCoroutine = StartCoroutine(LowerMusicVolume(snd_GoodScore.length));
    }

    public void PlayBadScore()
    {
        musicSource.PlayOneShot(snd_BadScore, badScoreVolume);

        if(volumeCoroutine != null)
            StopCoroutine(volumeCoroutine);

        volumeCoroutine = StartCoroutine(LowerMusicVolume(snd_GoodScore.length));
    }

    private IEnumerator LowerMusicVolume(float duration)
    {
        //Lower music volume
        yield return StartCoroutine(FadeMusic(loweredVolume));

        //Wait for SFX to finish
        yield return new WaitForSeconds(duration);

        //Restore Music Volume
        yield return StartCoroutine(FadeMusic(normalVolume));
    }

    private IEnumerator FadeMusic(float targetVolume)
    {
        float startVolume = musicSource.volume;
        float elapsed = 0f;

        while(elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            musicSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / fadeDuration);

            yield return null;
        }
        
        musicSource.volume = targetVolume;
    }
}
