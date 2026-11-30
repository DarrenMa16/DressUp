using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("BG Music")]
    [SerializeField] private AudioClip snd_DressupMusic;
    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 0.5f;

    [Header("SFX")]
    [SerializeField] private AudioClip snd_ButtonPress;
    [Range(0f, 1f)]
    [SerializeField] private float buttonVolume = 0.5f;
    [SerializeField] private AudioClip snd_EquipItem;
    [Range(0f, 1f)]
    [SerializeField] private float equipVolume = 0.5f;

    private AudioSource musicSource;

    void Awake()
    {
        //Only one SoundManager in the scene
        if(Instance != null && Instance != this)
        {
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
        musicSource.PlayOneShot(snd_ButtonPress);
        musicSource.volume = buttonVolume;
    }
    public void PlayEquipItem()
    {
        musicSource.PlayOneShot(snd_EquipItem);
        musicSource.volume = equipVolume;
    }
}
