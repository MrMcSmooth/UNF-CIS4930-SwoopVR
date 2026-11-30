using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreen : MonoBehaviour
{
    public static LoadingScreen Instance { get; private set; }

    [SerializeField] private GameObject blackScreen;
    [SerializeField] private float loadingDuration = 3f;

    private bool isLoading = false;

    private void Awake()
    {
        Instance = this;
        blackScreen.SetActive(false);
    }

    public void LoadScene(string sceneName)
    {
        if (isLoading)
            return;

        StartCoroutine(LoadSceneRoutine(sceneName));
    }

private IEnumerator LoadSceneRoutine(string sceneName)
{
    isLoading = true;

    blackScreen.SetActive(true);

    yield return new WaitForSecondsRealtime(loadingDuration);

    yield return SceneManager.LoadSceneAsync(sceneName);

    yield return new WaitForSecondsRealtime(0.2f);

    blackScreen.SetActive(false);

    isLoading = false;
}
}