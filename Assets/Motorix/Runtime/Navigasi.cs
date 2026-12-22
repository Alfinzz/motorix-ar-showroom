using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Adapted from Navigasi.cs in the course materials.
public sealed class Navigasi : MonoBehaviour
{
    public const string MainMenu = "Main_menu";
    public const string ArCamera = "AR_camera";

    [SerializeField] private CanvasGroup fade;
    [SerializeField] private GameObject howToUse;
    [SerializeField] private GameObject about;
    [SerializeField] private CanvasGroup mainMenuControls;

    private bool leaving;

    public void Configure(CanvasGroup transition, GameObject guide = null, GameObject credits = null,
        CanvasGroup menuControls = null)
    {
        fade = transition;
        howToUse = guide;
        about = credits;
        mainMenuControls = menuControls;
    }

    private IEnumerator Start()
    {
        yield return FadeTo(0f);
        if (!leaving)
            fade.blocksRaycasts = false;
    }

    private void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame != true || fade.blocksRaycasts)
            return;

        if (howToUse != null && (howToUse.activeSelf || about.activeSelf))
            ClosePanels();
        else if (gameObject.scene.name == ArCamera)
            LoadMultiSceneA();
    }

    public void LoadMultiSceneA() => ChangeScene(MainMenu);
    public void LoadMultiSceneB() => ChangeScene(ArCamera);
    public void ShowHowToUse() => ShowPanel(howToUse);
    public void ShowAbout() => ShowPanel(about);

    private void ShowPanel(GameObject panel)
    {
        mainMenuControls.interactable = false;
        panel.SetActive(true);
    }

    public void ClosePanels()
    {
        howToUse.SetActive(false);
        about.SetActive(false);
        mainMenuControls.interactable = true;
    }

    public void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void ChangeScene(string sceneName)
    {
        if (!leaving && Application.CanStreamedLevelBeLoaded(sceneName))
        {
            leaving = true;
            StartCoroutine(Transition(sceneName));
        }
    }

    private IEnumerator Transition(string sceneName)
    {
        fade.blocksRaycasts = true;
        yield return FadeTo(1f);
        yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
    }

    private IEnumerator FadeTo(float target)
    {
        const float duration = 0.22f;
        float start = fade.alpha;
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            fade.alpha = Mathf.SmoothStep(start, target, elapsed / duration);
            yield return null;
        }
        fade.alpha = target;
    }
}
