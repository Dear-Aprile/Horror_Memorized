using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractionUI : MonoBehaviour
{
    [Header("구독할 플레이어 감지기")]
    [SerializeField] private PlayerInteractor _interactor;
    [SerializeField] private ObjectInspector _inspector; // [추가]

    [Header("UI 요소 연결")]
    [SerializeField] private TMP_Text _promptText;
    [SerializeField] private RectTransform _crosshairRect;
    [SerializeField] private Image _crosshairImage;

    [Header("크로스헤어 반응 설정")]
    [SerializeField] private float _normalScale = 1f;
    [SerializeField] private float _interactScale = 1.6f;
    [SerializeField] private Color _normalColor = new Color(1f, 1f, 1f, 0.45f);
    [SerializeField] private Color _interactColor = new Color(1f, 1f, 1f, 1f);

    private string _explorePrompt = string.Empty;
    private string _inspectPrompt = string.Empty;

    private void Awake()
    {
        RefreshHUD();
    }

    private void OnEnable()
    {
        if (_interactor != null) _interactor.OnPromptChanged += HandleExplorePrompt;
        if (_inspector != null) _inspector.OnInspectPromptChanged += HandleInspectPrompt;
    }

    private void OnDisable()
    {
        if (_interactor != null) _interactor.OnPromptChanged -= HandleExplorePrompt;
        if (_inspector != null) _inspector.OnInspectPromptChanged -= HandleInspectPrompt;
    }

    private void HandleExplorePrompt(string prompt)
    {
        _explorePrompt = prompt;
        RefreshHUD();
    }

    private void HandleInspectPrompt(string prompt)
    {
        _inspectPrompt = prompt;
        RefreshHUD();
    }

    private void RefreshHUD()
    {
        string activePrompt = !string.IsNullOrEmpty(_inspectPrompt) ? _inspectPrompt : _explorePrompt;
        bool hasTarget = !string.IsNullOrEmpty(activePrompt);

        if (_promptText != null)
            _promptText.text = activePrompt;

        if (_crosshairRect != null)
            _crosshairRect.localScale = Vector3.one * (hasTarget ? _interactScale : _normalScale);

        if (_crosshairImage != null)
            _crosshairImage.color = hasTarget ? _interactColor : _normalColor;
    }
}