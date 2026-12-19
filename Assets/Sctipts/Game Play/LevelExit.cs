
using UnityEngine;
using System.Collections;

public class LevelExit : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] string TargetScene;
    [SerializeField] private AudioSource backgroundMusic;

    [Header("Gate Settings")]
    [SerializeField] bool hasGate = true;
    [SerializeField] Transform gate;
    [SerializeField] Vector3 openLocalPosition;
    [SerializeField] Collider gateBlocker;
    [SerializeField] float openingDuration = 1.5f;

    [Header("Exit Settings")]
    [SerializeField] Collider exitTrigger;

    [Header("Final Level Settings")]
    [SerializeField] private bool isFinalLevel = false;
    [SerializeField] private GameObject thankYouPanel;
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private float thankYouDuration = 5.5f;

    bool open = false;
    bool opening = false;

    private void Awake()
    {
        open = false;
        opening = false;

        if (exitTrigger != null)
            exitTrigger.enabled = true;

        if (hasGate && gateBlocker != null)
            gateBlocker.enabled = true;

        // Thank You Panel starts hidden
        if (thankYouPanel != null)
            thankYouPanel.SetActive(false);
    }

    public void OpenGet()
    {
        if (open || opening) return;

        open = true;

        if (hasGate && gate != null)
        {
            StartCoroutine(OpenGate());
        }
        else
        {
            Debug.Log("Exit unlocked!");
        }
    }

    IEnumerator OpenGate()
    {
        opening = true;

        Vector3 startPosition = gate.localPosition;
        Vector3 endPosition = openLocalPosition;

        float elapsed = 0f;

        while (elapsed < openingDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / openingDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            gate.localPosition =
                Vector3.Lerp(startPosition, endPosition, t);

            yield return null;
        }

        gate.localPosition = endPosition;

        if (gateBlocker != null)
            gateBlocker.enabled = false;

        opening = false;

        Debug.Log("Gate opened successfully!");
    }

    public void ExitLevel()
    {
        if (!open || opening) return;

        if (isFinalLevel)
        {
            if (thankYouPanel != null)
            {
                Time.timeScale = 1f;

                // Stop background music
                if (backgroundMusic != null)
                    backgroundMusic.Stop();

                
                // Hide all game UI
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.HideAllGameUI();
                }

                // Show only Thank You Panel
                thankYouPanel.SetActive(true);

                StartCoroutine(FinishGame());
            }

            return;
        }

        UIManager.Instance.TryLoadScene(TargetScene);
    }
    IEnumerator FinishGame()
    {
        yield return new WaitForSeconds(thankYouDuration);

        UIManager.Instance.TryLoadScene(mainMenuScene);
    }
}
