using UnityEngine;

public class SoundFXManager : MonoBehaviour
{
    public static SoundFXManager Instance { get; private set; }

    [Header("Audio Source Prefab")]
    [SerializeField] private AudioSource soundFXObject;

    private void Awake()
    {
       
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            
            Destroy(gameObject);
        }
    }

    
    public void PlaySoundFXClip(AudioClip audioClip, Transform spawnTransform, float volume)
    {
        if (audioClip == null || soundFXObject == null || spawnTransform == null) return;

        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);

        audioSource.clip = audioClip;
        audioSource.volume = Mathf.Clamp01(volume);
        audioSource.spatialBlend = 1.0f; 
        audioSource.Play();

        Destroy(audioSource.gameObject, audioClip.length);
    }

    
    public void PlayButtonClickSound(AudioClip clip, float volume = 1.0f)
    {
        if (clip == null || soundFXObject == null) return;

        
        AudioSource audioSource = Instantiate(soundFXObject, Vector3.zero, Quaternion.identity);

        
        DontDestroyOnLoad(audioSource.gameObject);

        audioSource.spatialBlend = 0f; 
        audioSource.clip = clip;
        audioSource.volume = Mathf.Clamp01(volume);
        audioSource.Play();

        Destroy(audioSource.gameObject, clip.length);
    }

    
    public void PlayUISound(AudioClip clip, float volume = 1.0f)
    {
        PlayButtonClickSound(clip, volume);
    }

    
    public void PlayButtonClickSoundLoud(AudioClip clip)
    {
        PlayButtonClickSound(clip, 1.0f);
    }
}