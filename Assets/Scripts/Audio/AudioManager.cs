using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    [SerializeField] private AudioClip mainBGM;
    [SerializeField] private AudioClip arenaBGM;

    [SerializeField] private AudioClip victoryMusic;
    [SerializeField] private AudioClip defeatMusic;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;        
        }
    }
    void Start()
    {
        PlayMainBGM();
    }
    public void PlaySFX(AudioClip audioClip, Transform spawnTransform, float volume)
    {
        AudioSource audioSource = Instantiate(sfxSource, spawnTransform.position, Quaternion.identity);
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.Play();
        float clipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, clipLength);
    }
    public void PlayMusic(AudioClip musicClip)
    {
        if (musicSource.clip == musicClip && musicSource.isPlaying) return;

        AudioSource audioSource = Instantiate(sfxSource, transform.position, Quaternion.identity);
        audioSource.clip = musicClip;
        audioSource.volume = 1f;
        audioSource.loop = true;
        audioSource.Play();

    }
    public void PlayMainBGM()
    {
        PlayMusic(mainBGM);
    }
    public void PlayArenaBGM()
    {
        PlayMusic(arenaBGM);
    }
    public void PlayVictoryMusic()
    {
        PlayMusic(victoryMusic);
    }
    public void PlayDefeatMusic()
    {
        PlayMusic(defeatMusic);
    }
}
