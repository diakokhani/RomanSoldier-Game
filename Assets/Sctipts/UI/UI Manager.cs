
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;
using System.Collections;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Mobile Controls")]
    [SerializeField] private GameObject MobileController;

    [Header("UI References")]
    [SerializeField] private GameObject MainMenu;
    [SerializeField] private GameObject HUD;
    [SerializeField] private GameObject PauseMenu;
    [SerializeField] private GameObject GameOverMenu;
    [SerializeField] private GameObject Loadingscreen;
    [SerializeField] private Slider LoadingscreenSlider;

    public HealthDispaly HealthDispaly;
    public ProgressUI progressUI;

    public static UIManager Instance { get; private set; }

    Coroutine SceneLoadingCoroution;

    #region Unity Methods

    private void Awake()
    {
        Instance = this;

        if (GameOverMenu != null)
            GameOverMenu.SetActive(false);

        if (PauseMenu != null)
            PauseMenu.SetActive(false);

        if (MainMenu != null)
            MainMenu.SetActive(false);

        if (HUD != null)
            HUD.SetActive(false);

        if (Loadingscreen != null)
            Loadingscreen.SetActive(false);

        SetMobileController(false);
    }

    #endregion

    void SetMobileController(bool state)
    {
        if (MobileController != null)
            MobileController.SetActive(state);
    }

    public void Exit()
    {
        Debug.Log("Game Exited");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void StartGame()
    {
        Debug.Log("Start Game Clicked!");

        Time.timeScale = 1f;

        TryLoadScene("FirstLevel");
    }

    public void TryLoadScene(string SceneName)
    {
        if (SceneLoadingCoroution == null)
        {
            SceneLoadingCoroution = StartCoroutine(LoadScene(SceneName));
        }
    }

    IEnumerator LoadScene(string sceneName)
    {
        if (Loadingscreen == null || LoadingscreenSlider == null)
        {
            Debug.LogError("Loading Screen or Slider is not assigned!");
            SceneLoadingCoroution = null;
            yield break;
        }

        Loadingscreen.SetActive(true);
        LoadingscreenSlider.value = 0f;

        AsyncOperation loadingOperation = SceneManager.LoadSceneAsync(sceneName);

        if (loadingOperation == null)
        {
            Debug.LogError("Scene could not be loaded: " + sceneName);
            SceneLoadingCoroution = null;
            yield break;
        }

        while (!loadingOperation.isDone)
        {
            LoadingscreenSlider.value =
                Mathf.Clamp01(loadingOperation.progress / 0.9f);

            yield return null;
        }

        LoadingscreenSlider.value = 1f;
        SceneLoadingCoroution = null;
    }

    public void ExitToMainMenu()
    {
        Time.timeScale = 1f;

        if (PauseMenu != null)
            PauseMenu.SetActive(false);

        SetMobileController(false);

        TryLoadScene("MainMenu");
    }

    [ContextMenu("Show Game Over Menu")]
    public void ShowGameOverMenu()
    {
        if (PauseMenu != null && PauseMenu.activeSelf)
            return;

        if (GameOverMenu != null)
            GameOverMenu.SetActive(true);

        SetMobileController(false);

        ClearCameraTarget();
    }

    public void ShowHUD()
    {
        if (GameOverMenu != null)
            GameOverMenu.SetActive(false);

        if (PauseMenu != null)
            PauseMenu.SetActive(false);

        if (MainMenu != null)
            MainMenu.SetActive(false);

        if (HUD != null)
            HUD.SetActive(true);

        SetMobileController(true);

        Time.timeScale = 1f;
    }

    public void ShowMainMenu()
    {
        if (GameOverMenu != null)
            GameOverMenu.SetActive(false);

        if (PauseMenu != null)
            PauseMenu.SetActive(false);

        if (MainMenu != null)
            MainMenu.SetActive(true);

        if (HUD != null)
            HUD.SetActive(false);

        SetMobileController(false);

        Time.timeScale = 1f;
    }

    void ShowPauseMenu()
    {
        if (GameOverMenu != null && GameOverMenu.activeSelf)
            return;

        if (PauseMenu != null)
            PauseMenu.SetActive(true);

        SetMobileController(false);

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        if (PauseMenu != null)
            PauseMenu.SetActive(false);

        Time.timeScale = 1f;

        bool shouldShowControls =
            HUD != null &&
            HUD.activeSelf &&
            (GameOverMenu == null || !GameOverMenu.activeSelf);

        SetMobileController(shouldShowControls);
    }

    public void TogglePause()
    {
        if (PauseMenu == null)
            return;

        if (PauseMenu.activeSelf)
        {
            ResumeGame();
        }
        else
        {
            ShowPauseMenu();
        }
    }

    [ContextMenu("Restart Current Level")]
    public void ReatartLevel()
    {
        Time.timeScale = 1f;

        if (GameOverMenu != null)
            GameOverMenu.SetActive(false);

        if (PauseMenu != null)
            PauseMenu.SetActive(false);

        SetMobileController(false);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void HideAllGameUI()
    {
        // Hide mobile controls
        SetMobileController(false);

        // Hide all menus
        if (MainMenu != null)
            MainMenu.SetActive(false);

        if (HUD != null)
            HUD.SetActive(false);

        if (PauseMenu != null)
            PauseMenu.SetActive(false);

        if (GameOverMenu != null)
            GameOverMenu.SetActive(false);

        // Hide progress UI
        if (progressUI != null)
            progressUI.gameObject.SetActive(false);

        // Hide health display
        if (HealthDispaly != null)
            HealthDispaly.gameObject.SetActive(false);

        Debug.Log("All Game UI Hidden!");
    }

    void ClearCameraTarget()
    {
        var brain = CinemachineBrain.GetActiveBrain(0);

        if (brain == null || brain.ActiveVirtualCamera == null)
            return;

        var cam = brain.ActiveVirtualCamera as CinemachineCamera;

        if (cam != null)
            cam.Target.TrackingTarget = null;
    }
}
