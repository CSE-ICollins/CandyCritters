using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LoadingScreenManager : MonoBehaviour
{
    public static LoadingScreenManager Instance { get; private set; }

    [Header("UI Visual Elements (Only assign inside Scene00)")]
    [SerializeField] private Slider loadingProgressBar;
    [SerializeField] private TextMeshProUGUI progressTextPercent;

    private static int targetSceneIndex = 2; 

    private void Awake()
    {
        // Setup persistent Global Manager Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // Safe check: If we boot up straight from Scene 0, auto-run the sequence!
        if (SceneManager.GetActiveScene().buildIndex == 0)
        {
            StartCoroutine(LoadTargetSceneAsynchronously());
        }
    }

    // Call this method from your Main Menu Start Button or level exit scripts!
    public void InitiateLoadSequence(int sceneBuildIndexToLoad)
    {
        targetSceneIndex = sceneBuildIndexToLoad;
        
        // Open the loading screen layout scene layer (Index 0)
        SceneManager.LoadScene(0);
        
        // Fire up the background scene loading thread
        StartCoroutine(LoadTargetSceneAsynchronously());
    }

    private IEnumerator LoadTargetSceneAsynchronously()
    {
        // 1. Give the graphics array a split second to settle
        yield return new WaitForSeconds(0.3f);

        // Re-locate visual assets within the newly loaded Scene00 context
        FindLoadingSceneUIElements();

        // 2. Start streaming the gameplay level assets silently in the background
        AsyncOperation operation = SceneManager.LoadSceneAsync(targetSceneIndex);
        
        // Prevent Unity from instantly switching screens the second data finishes reading
        operation.allowSceneActivation = false; 

        float fakeProgress = 0f;

        // 3. Smooth pacing loop to showcase your 4-color rainbow gradient bar!
        while (fakeProgress < 1f)
        {
            // SPEED DIAL: Higher multipliers make it fast. 
            // 0.3f forces it to take roughly 3 seconds to complete!
            fakeProgress += Time.deltaTime * 0.3f; 
            
            // Lock value safely between 0% and 100%
            float smoothProgress = Mathf.Clamp01(fakeProgress);

            if (loadingProgressBar != null)
            {
                loadingProgressBar.value = smoothProgress;
            }

            if (progressTextPercent != null)
            {
                progressTextPercent.text = $"LOADING INGREDIENTS... {Mathf.RoundToInt(smoothProgress * 100f)}%";
            }

            yield return null; 
        }

        // 4. Verification safety check: Ensure real engine asset parsing is actually done
        while (operation.progress < 0.9f)
        {
            yield return null;
        }

        // All done! Safely drop the loading screen curtain and drop the player into the scene!
        operation.allowSceneActivation = true;
    }

    private void FindLoadingSceneUIElements()
    {
        // Unity 6 Modern Syntax - Clears the yellow console warnings completely!
        if (loadingProgressBar == null)
        {
            loadingProgressBar = Object.FindAnyObjectByType<Slider>();
        }

        if (progressTextPercent == null)
        {
            progressTextPercent = Object.FindAnyObjectByType<TextMeshProUGUI>();
        }
    }
}