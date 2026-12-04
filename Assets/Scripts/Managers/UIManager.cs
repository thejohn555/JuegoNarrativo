using Assets.Scripts.EventBuses.Events;
using EventBuses;
using System.Collections;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : Singleton<UIManager>
{
    [SerializeField] private CanvasGroup transitionCanvasGroup;
    [SerializeField] private float transitionDuration = 2.5f;
    [SerializeField] private Texture2D defaultCursorTexture;

    [Header("Configuración de Escenas")]
    [SerializeField] private string[] levelScenesToFade;
    [SerializeField] private EventBusSO eventBus;

    // 1. SUSCRIPCIÓN AL EVENTO (Crucial para que OnSceneLoaded funcione)

    public override void Awake()
    {
        base.Awake();
        ResetDefaultCursor();
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        transitionCanvasGroup.alpha = 0f;
        transitionCanvasGroup.blocksRaycasts = false;
    }

    public void ResetDefaultCursor()
    {
        if (defaultCursorTexture) Cursor.SetCursor(defaultCursorTexture, new Vector2(58f, 12f), CursorMode.ForceSoftware);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "TabernaGood")
        {
            Debug.Log("changingMusic");
            eventBus.Publish<OnMusicPlay>(new OnMusicPlay(Audio.Enums.MusicID.Tabern));
        }
        else if(scene.name == "SequenceIntroTaberna")
        {
            eventBus.Publish<OnMusicPlay>(new OnMusicPlay(Audio.Enums.MusicID.Sequence));
        }
           
        ResetDefaultCursor();
        if (levelScenesToFade.Contains(scene.name))
        {
            StartCoroutine(FadeInRoutine());
        }
        else
        {
            transitionCanvasGroup.alpha = 0f;
            transitionCanvasGroup.blocksRaycasts = false;
        }
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(TransitionAndLoad(sceneName));
    }

    private IEnumerator TransitionAndLoad(string sceneName)
    {
        transitionCanvasGroup.blocksRaycasts = true;
        yield return StartCoroutine(Fade(1f));

        SceneManager.LoadSceneAsync(sceneName);
    }

    public IEnumerator FadeInRoutine()
    {
        transitionCanvasGroup.alpha = 1f;
        yield return StartCoroutine(Fade(0f, transitionDuration));

        transitionCanvasGroup.blocksRaycasts = false;
    }

    public IEnumerator Fade(float targetAlpha, float transitionDuration = 1.5f)
    {
        float startAlpha = transitionCanvasGroup.alpha;
        float time = 0f;

        while (time < transitionDuration)
        {
            time += Time.unscaledDeltaTime;
            transitionCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / transitionDuration);
            yield return null;
        }

        transitionCanvasGroup.alpha = targetAlpha;
    }
}