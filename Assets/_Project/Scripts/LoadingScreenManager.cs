using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LoadingScreenManager : MonoBehaviour
{
    public static LoadingScreenManager Instance { get; private set; }

    
    private Slider loadingProgressBar;
    private TextMeshProUGUI progressTextPercent;

    private static string targetSceneName = "Scene02_GameplayGrid"; 
    private bool isLoading = false;

    private void Awake()
    {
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

    public void SetUIReferences(Slider progressBar, TextMeshProUGUI textPercent)
    {
        loadingProgressBar = progressBar;
        progressTextPercent = textPercent;
    }

    public void InitiateLoadSequence(string sceneNameToLoad)
    {
        if (isLoading) return; 
        
        targetSceneName = sceneNameToLoad;
        StartCoroutine(SwitchToLoadingSceneRoutine());
    }

    private IEnumerator SwitchToLoadingSceneRoutine()
    {
        isLoading = true;

        
        Time.timeScale = 1f;

        AsyncOperation loadLoadingScene = SceneManager.LoadSceneAsync("Scene00_LoadingScreen");
        
        while (!loadLoadingScene.isDone)
        {
            yield return null;
        }

        
        yield return StartCoroutine(LoadTargetSceneAsynchronously());

        isLoading = false;
    }

    private IEnumerator LoadTargetSceneAsynchronously()
    {
        yield return new WaitForSecondsRealtime(0.1f);

        AsyncOperation operation = SceneManager.LoadSceneAsync(targetSceneName);
        
        if (operation == null)
        {
            Debug.LogError($"[LoadingScreenManager] Failed to load scene: '{targetSceneName}'. Check your Build Settings!");
            isLoading = false;
            yield break;
        }

        operation.allowSceneActivation = false; 

        float fakeProgress = 0f;

        
        while (fakeProgress < 1f)
        {
            fakeProgress += Time.unscaledDeltaTime * 0.8f; 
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

        
        while (operation.progress < 0.89f)
        {
            yield return null;
        }

        
        operation.allowSceneActivation = true;
    }
}