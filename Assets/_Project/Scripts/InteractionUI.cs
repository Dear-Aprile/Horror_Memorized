using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractionUI : MonoBehaviour
{
    [Header("구독할 플레이어 감지기")]
    [SerializeField] private PlayerInteractor _interactor;

    [Header("UI 요소 연결")]
    [SerializeField] private TMP_Text _promptText;
    [SerializeField] private RectTransform _crosshairRect;
    [SerializeField] private Image _crosshairImage;

    [Header("크로스헤어 반응 설정")]
    [SerializeField] private float _normalScale = 1f;
    [SerializeField] private float _interactScale = 1.6f;
    [SerializeField] private Color _normalColor = new Color(1f, 1f, 1f, 0.45f);
    [SerializeField] private Color _interactColor = new Color(1f, 1f, 1f, 1f);

    private void Awake()
    {
        // 게임 시작 시 문구는 비우고 크로스헤어는 기본 상태로 초기화
        UpdatePrompt(string.Empty);
    }

    private void OnEnable()
    {
        if (_interactor != null)
            _interactor.OnPromptChanged += UpdatePrompt;
    }

    private void OnDisable()
    {
        if (_interactor != null)
            _interactor.OnPromptChanged -= UpdatePrompt;
    }

    private void UpdatePrompt(string prompt)
    {
        bool hasTarget = !string.IsNullOrEmpty(prompt);

        if (_promptText != null)
            _promptText.text = prompt;

        if (_crosshairRect != null)
            _crosshairRect.localScale = Vector3.one * (hasTarget ? _interactScale : _normalScale);

        if (_crosshairImage != null)
            _crosshairImage.color = hasTarget ? _interactColor : _normalColor;
    }
}