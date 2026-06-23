using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public AudioClip menuMusic;

    private AudioSource audioSource;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Создаём Audio Source автоматически если его нет
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.loop = true;
        audioSource.playOnAwake = false;

        float saved = PlayerPrefs.GetFloat("MusicVolume", 1f);
        audioSource.volume = saved;
    }

    void Start()
    {
        if (menuMusic != null)
        {
            audioSource.clip = menuMusic;
            audioSource.Play();
            Debug.Log("Музыка запущена: " + menuMusic.name);
        }
        else
        {
            Debug.LogError("Menu Music не назначен! Перетащи файл в поле Menu Music");
        }
    }

    public void SetVolume(float value)
    {
        if (audioSource != null)
            audioSource.volume = value;
        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    public float GetVolume()
    {
        return PlayerPrefs.GetFloat("MusicVolume", 1f);
    }
}