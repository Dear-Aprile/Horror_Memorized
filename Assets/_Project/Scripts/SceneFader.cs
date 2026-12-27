using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFader : MonoBehaviour
{
    private static SceneFader _instance;
    public static SceneFader Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("SceneFader");
                _instance = go.AddComponent<SceneFader>();
            }
            return _instance;
        }
    }

    private CanvasGroup _canvasGroup;
    private bool _isTransitioning;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
        BuildOverlayCanvas();
    }

    // 씬마다 페이드 UI를 따로 만들지 않도록 코드로 최상단(Order 999) 검은 화면 생성
    private void BuildOverlayCanvas()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        gameObject.AddComponent<GraphicRaycaster>();
        _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        _canvasGroup.alpha = 0f;
        _canvasGroup.blocksRaycasts = false;

        GameObject imgObj = new GameObject("FadeImage");
        imgObj.transform.SetParent(transform, false);

        Image img = imgObj.AddComponent<Image>();
        img.color = Color.black;

        RectTransform rt = img.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    public void LoadScene(string sceneName, float fadeDuration = 0.6f)
    {
        if (_isTransitioning) return;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"[SceneFader] '{sceneName}' 씬을 찾을 수 없습니다. File → Build Profiles의 Scene List에 씬을 추가하세요.");
            return;
        }

        StartCoroutine(TransitionRoutine(sceneName, fadeDuration));
    }

    private IEnumerator TransitionRoutine(string sceneName, float duration)
    {
        _isTransitioning = true;
        _canvasGroup.blocksRaycasts = true; // 전환 중 버튼 중복 클릭 차단

        // 1. 화면 어두워짐 (Time.timeScale이 0이어도 동작하도록 unscaledDeltaTime 사용)
        yield return Fade(0f, 1f, duration);

        Time.timeScale = 1f;

        // 2. 비동기 씬 로드
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone)
            yield return null;

        // 3. 새 씬에서 서서히 밝아짐
        yield return Fade(1f, 0f, duration);

        _canvasGroup.blocksRaycasts = false;
        _isTransitioning = false;
    }

    private IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            _canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
            yield return null;
        }
        _canvasGroup.alpha = endAlpha;
    }
}