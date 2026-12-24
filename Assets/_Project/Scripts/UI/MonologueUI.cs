using System.Collections;
using TMPro;
using UnityEngine;

public class MonologueUI : MonoBehaviour
{
    [Header("구독할 추리 매니저")]
    [SerializeField] private DeductionManager _deductionManager;

    [Header("자막 UI 요소")]
    [SerializeField] private CanvasGroup _canvasGroup; // 투명도(Alpha) 일괄 제어용
    [SerializeField] private TMP_Text _monologueText;

    [Header("자막 페이드 타이밍 (초)")]
    [SerializeField] private float _fadeInDuration = 0.35f;
    [SerializeField] private float _holdDuration = 3.5f;
    [SerializeField] private float _fadeOutDuration = 0.6f;

    private Coroutine _displayCoroutine;

    private void Awake()
    {
        // 게임 시작 시 자막은 완전히 투명하게 숨김
        if (_canvasGroup != null)
            _canvasGroup.alpha = 0f;
    }

    private void OnEnable()
    {
        if (_deductionManager != null)
            _deductionManager.OnClueCollected += HandleClueCollected;
    }

    private void OnDisable()
    {
        if (_deductionManager != null)
            _deductionManager.OnClueCollected -= HandleClueCollected;
    }

    private void HandleClueCollected(ClueData clue)
    {
        if (clue == null || string.IsNullOrEmpty(clue.MonologueText)) return;
        ShowMonologue(clue.MonologueText);
    }

    // 추후 컷씬이나 특정 이벤트에서도 자유롭게 자막을 띄울 수 있도록 public으로 개방
    public void ShowMonologue(string message)
    {
        if (string.IsNullOrEmpty(message) || _monologueText == null || _canvasGroup == null) return;

        // 이전 자막이 아직 떠 있다면 깔끔하게 중단하고 새 자막으로 교체
        if (_displayCoroutine != null)
            StopCoroutine(_displayCoroutine);

        _displayCoroutine = StartCoroutine(DisplayRoutine(message));
    }

    private IEnumerator DisplayRoutine(string message)
    {
        _monologueText.text = $"\"{message}\"";

        // 1. 서서히 나타나기 (Fade In)
        yield return FadeCanvasGroup(_canvasGroup.alpha, 1f, _fadeInDuration);

        // 2. 읽기 좋게 유지
        yield return new WaitForSeconds(_holdDuration);

        // 3. 서서히 사라지기 (Fade Out)
        yield return FadeCanvasGroup(1f, 0f, _fadeOutDuration);

        _displayCoroutine = null;
    }

    private IEnumerator FadeCanvasGroup(float startAlpha, float endAlpha, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            _canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
            yield return null;
        }
        _canvasGroup.alpha = endAlpha;
    }
}