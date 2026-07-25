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

    public void InitiateLoadSequence(string sceneNameToLoad)
    {
        if (isLoading) return; // Prevent double trigger
        
        targetSceneName = sceneNameToLoad;
        StartCoroutine(SwitchToLoadingSceneRoutine());
    }

    private IEnumerator SwitchToLoadingSceneRoutine()
    {
        isLoading = true;

        
        AsyncOperation loadLoadingScene = SceneManager.LoadSceneAsync("Scene00_LoadingScreen");
        
        while (!loadLoadingScene.isDone)
        {
            yield return null;
        }

        
        FindLoadingSceneUIElements();
        yield return StartCoroutine(LoadTargetSceneAsynchronously());

        isLoading = false;
    }

    private IEnumerator LoadTargetSceneAsynchronously()
    {
        yield return new WaitForSeconds(0.1f);

        AsyncOperation operation = SceneManager.LoadSceneAsync(targetSceneName);
        operation.allowSceneActivation = false; 

        float fakeProgress = 0f;

        while (fakeProgress < 1f)
        {
            fakeProgress += Time.deltaTime * 0.5f; 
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

        while (operation.progress < 0.9f)
        {
            yield return null;
        }

        operation.allowSceneActivation = true;
    }

    private void FindLoadingSceneUIElements()
    {
        loadingProgressBar = Object.FindAnyObjectByType<Slider>();
        progressTextPercent = Object.FindAnyObjectByType<TextMeshProUGUI>();
    }
}