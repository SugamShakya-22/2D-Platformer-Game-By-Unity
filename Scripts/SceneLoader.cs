using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    public static string targetScene;

    [Header("UI References")]
    public Slider progressBar;
    public Text loadingText;

    [Header("Settings")]
    public float minLoadingTime = 2f; // minimum visible duration
    public float smoothSpeed = 0.5f;  // how fast progress bar fills

    void Start()
    {
        AudioManager.Instance?.StopMusic();
        if (!string.IsNullOrEmpty(targetScene))
        {
            StartCoroutine(LoadTargetSceneSmooth());
        }
    }

    // Call this from other scripts instead of SceneManager.LoadScene
    public static void Load(string sceneName)
    {
        targetScene = sceneName;
        SceneManager.LoadScene("LoadingScene"); // only open loading scene
    }

    IEnumerator LoadTargetSceneSmooth()
    {
        float elapsedTime = 0f;
        float displayedProgress = 0f;

        AsyncOperation operation = SceneManager.LoadSceneAsync(targetScene);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            // Unity async progress goes 0 -> 0.9
            float targetProgress = Mathf.Clamp01(operation.progress / 0.9f);

            // Smoothly animate the displayed progress
            displayedProgress = Mathf.MoveTowards(displayedProgress, targetProgress, smoothSpeed * Time.deltaTime);
            if (progressBar != null) progressBar.value = displayedProgress;
            if (loadingText != null)
                loadingText.text = $"Loading... {Mathf.RoundToInt(displayedProgress * 100)}%";

            elapsedTime += Time.deltaTime;

            // Only activate the scene when progress is 100% AND min loading time has passed
            if (displayedProgress >= 1f && elapsedTime >= minLoadingTime)
            {
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
