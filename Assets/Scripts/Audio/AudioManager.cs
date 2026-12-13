using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    [SerializeField] private AudioClip mainMenuBGM;
    [SerializeField] private AudioClip mainBGM;
    [SerializeField] private AudioClip arenaBGM;

    [SerializeField] private AudioClip victoryMusic;
    [SerializeField] private AudioClip defeatMusic;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        if (musicSource != null && !musicSource.gameObject.scene.IsValid())
        {
            musicSource = Instantiate(musicSource, transform);
        }
    }

    void Start()
    {

    }

    public void PlaySFX(AudioClip audioClip, Transform spawnTransform, float volume)
    {
        if (audioClip == null || sfxSource == null) return;

        AudioSource audioSource = Instantiate(sfxSource, spawnTransform.position, Quaternion.identity);
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.Play();
        Destroy(audioSource.gameObject, audioClip.length);
    }

    public void PlayMusic(AudioClip musicClip, bool loop = true)
    {
        if (musicClip == null || musicSource == null) return;
        if (musicSource.clip == musicClip && musicSource.isPlaying) return;

        musicSource.Stop();
        musicSource.clip = musicClip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void PlayMainMenuBGM()
    {
        PlayMusic(mainMenuBGM, true);
    }

    public void PlayMainBGM()
    {
        PlayMusic(mainBGM, true);
    }

    public void PlayArenaBGM()
    {
        PlayMusic(arenaBGM, true);
    }

    public void PlayVictoryMusic()
    {
        PlayMusic(victoryMusic, false);
    }

    public void PlayDefeatMusic()
    {
        PlayMusic(defeatMusic, false);
    }
}