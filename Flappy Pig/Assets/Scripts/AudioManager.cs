using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public AudioSource musicSource;
    public AudioSource soundFXSource;

    public AudioClip MusicClip1;
    public AudioClip MusicClip2;

    public AudioClip soundFXClip1;
    public AudioClip soundFXClip2;
    [Range(0f, 1f)] [SerializeField] private float soundFXClip2Volume = 0.5f;
    [SerializeField] private string gameSceneName = "gamePlay";

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        PlayMusicForScene(SceneManager.GetActiveScene());
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene);
    }

    private void PlayMusicForScene(Scene scene)
    {
        if (musicSource == null) return;

        AudioClip targetClip = scene.name == gameSceneName ? MusicClip2 : MusicClip1;
        if (targetClip == null) return;
        if (musicSource.clip == targetClip && musicSource.isPlaying) return;

        musicSource.clip = targetClip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayPigJumpSound()
    {
        soundFXSource.PlayOneShot(soundFXClip1);
    }

    public void GetPointSound()
    {
        soundFXSource.PlayOneShot(soundFXClip2, soundFXClip2Volume);
    }

    
}
