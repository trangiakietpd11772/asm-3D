using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance; 

    public AudioSource musicSource;      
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

  
    public void PlayMusic(AudioClip clip, bool loop = true, float volume = 1f)
    {
        if (musicSource.clip == clip && musicSource.isPlaying)
            return; 

        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.volume = volume;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    
    public void SetVolume(float volume)
    {
        musicSource.volume = Mathf.Clamp01(volume);
    }

}
