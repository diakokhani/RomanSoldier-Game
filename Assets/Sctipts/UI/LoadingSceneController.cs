
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingSceneController : MonoBehaviour
{
    [SerializeField] private Slider loadingSlider;
    [SerializeField] private string nextSceneName = "MainMenu";

    private void Start()
    {
        StartCoroutine(LoadMainMenu());
    }

    IEnumerator LoadMainMenu()
    {
        loadingSlider.value = 0f;

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(nextSceneName);

        operation.allowSceneActivation = false;

        float timer = 0f;

        while (operation.progress < 0.9f || timer < 1.2f)
        {
            timer += Time.unscaledDeltaTime;

            loadingSlider.value =
                Mathf.Clamp01(operation.progress / 0.9f);

            yield return null;
        }

        loadingSlider.value = 1f;

        yield return new WaitForSecondsRealtime(0.2f);

        operation.allowSceneActivation = true;
    }
}
