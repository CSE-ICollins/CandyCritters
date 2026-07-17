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

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "Scene00_LoadingScreen")
        {
            StartCoroutine(LoadTargetSceneAsynchronously());
        }
    }

    public void InitiateLoadSequence(string sceneNameToLoad)
    {
        targetSceneName = sceneNameToLoad;
        SceneManager.LoadScene("Scene00_LoadingScreen");
        StartCoroutine(LoadTargetSceneAsynchronously());
    }

    private IEnumerator LoadTargetSceneAsynchronously()
    {
        yield return new WaitForSeconds(0.3f);

        FindLoadingSceneUIElements();

        AsyncOperation operation = SceneManager.LoadSceneAsync(targetSceneName);
        operation.allowSceneActivation = false; 

        float fakeProgress = 0f;

        while (fakeProgress < 1f)
        {
            fakeProgress += Time.deltaTime * 0.3f; 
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