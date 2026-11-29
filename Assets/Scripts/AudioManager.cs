using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Clips de Audio")]
    public AudioClip musicaFondo;
    public AudioClip sfxSalto;
    public AudioClip sfxAtaque;
    public AudioClip sfxDao;
    public AudioClip sfxMoneda;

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

    private void Start()
    {
        if (musicSource != null && musicaFondo != null)
        {
            musicSource.clip = musicaFondo;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void ReproducirSfx(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}