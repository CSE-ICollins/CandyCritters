using UnityEngine;
using UnityEngine.UI;

public class UIButtonSoundManager : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip buttonClickSound;
    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.5f;

    private void Awake()
    {
        
        Button[] allButtons = GetComponentsInChildren<Button>(true);

        foreach (Button btn in allButtons)
        {
            btn.onClick.AddListener(PlayClickSound);
        }
    }

    private void PlayClickSound()
    {
        if (SoundFXManager.Instance != null && buttonClickSound != null)
        {
            
            SoundFXManager.Instance.PlayButtonClickSound(buttonClickSound, volume);
        }
    }
}