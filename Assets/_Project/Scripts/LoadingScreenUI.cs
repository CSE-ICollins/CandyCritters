using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoadingScreenUI : MonoBehaviour
{
    [Header("Specific UI References")]
    [SerializeField] private Slider loadingProgressBar;
    [SerializeField] private TextMeshProUGUI progressTextPercent;

    private void Awake()
    {
        
        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.SetUIReferences(loadingProgressBar, progressTextPercent);
        }
    }
}