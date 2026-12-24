using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KeypadUI : MonoBehaviour
{
    [Header("시스템 연결")]
    [SerializeField] private PlayerStateManager _stateManager;

    [Header("키패드 UI 요소")]
    [SerializeField] private GameObject _keypadPanel;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _codeDisplayText;
    [SerializeField] private TMP_Text _feedbackText;
    [SerializeField] private Transform _gridParent;
    [SerializeField] private Button _keyButtonPrefab;

    private LockedDrawer _currentDrawer;
    private string _currentInput = string.Empty;
    private bool _isProcessing = false;
    private Coroutine _resultCoroutine;

    private static readonly string[] KeyLabels =
    {
        "1", "2", "3",
        "4", "5", "6",
        "7", "8", "9",
        "지움", "0", "닫기"
    };

    private void Awake()
    {
        BuildKeypadButtons();

        if (_keypadPanel != null)
            _keypadPanel.SetActive(false);
    }

    private void OnEnable()
    {
        LockedDrawer.OnKeypadRequested += OpenKeypad;
    }

    private void OnDisable()
    {
        LockedDrawer.OnKeypadRequested -= OpenKeypad;
    }

    private void BuildKeypadButtons()
    {
        if (_gridParent == null || _keyButtonPrefab == null) return;

        foreach (string label in KeyLabels)
        {
            Button btn = Instantiate(_keyButtonPrefab, _gridParent);
            btn.name = $"Key_{label}";

            TMP_Text txt = btn.GetComponentInChildren<TMP_Text>();
            if (txt != null) txt.text = label;

            string captured = label;
            btn.onClick.AddListener(() => OnKeyClicked(captured));
        }
    }

    private void OpenKeypad(LockedDrawer drawer)
    {
        if (drawer == null || _stateManager.CurrentState != PlayerState.Explore) return;

        _currentDrawer = drawer;
        _currentInput = string.Empty;
        _isProcessing = false;

        if (_titleText != null) _titleText.text = drawer.DrawerName;
        if (_feedbackText != null) _feedbackText.text = "4자리 비밀번호를 입력하세요.";
        UpdateDisplay();

        _keypadPanel.SetActive(true);
        _stateManager.SetState(PlayerState.Keypad);
    }

    private void CloseKeypad()
    {
        if (_resultCoroutine != null)
        {
            StopCoroutine(_resultCoroutine);
            _resultCoroutine = null;
        }

        _isProcessing = false;
        _currentDrawer = null;
        _keypadPanel.SetActive(false);
        _stateManager.SetState(PlayerState.Explore);
    }

    private void OnKeyClicked(string key)
    {
        if (_isProcessing || _currentDrawer == null) return;

        if (key == "닫기")
        {
            CloseKeypad();
            return;
        }

        if (key == "지움")
        {
            _currentInput = string.Empty;
            if (_feedbackText != null) _feedbackText.text = "4자리 비밀번호를 입력하세요.";
            UpdateDisplay();
            return;
        }

        // 숫자 입력 (최대 4자리)
        if (_currentInput.Length >= 4) return;

        _currentInput += key;
        UpdateDisplay();

        if (_currentInput.Length == 4)
        {
            _resultCoroutine = StartCoroutine(VerifyCodeRoutine());
        }
    }

    private IEnumerator VerifyCodeRoutine()
    {
        _isProcessing = true;

        if (_currentInput == _currentDrawer.CorrectCode)
        {
            if (_feedbackText != null)
                _feedbackText.text = "<color=#7FFFD4>잠금이 해제되었습니다.</color>";

            yield return new WaitForSeconds(0.45f);

            LockedDrawer unlockedDrawer = _currentDrawer;
            CloseKeypad();
            unlockedDrawer.UnlockAndOpen();
        }
        else
        {
            if (_feedbackText != null)
                _feedbackText.text = "<color=#FF7777>비밀번호가 일치하지 않습니다.</color>";

            yield return new WaitForSeconds(0.65f);

            _currentInput = string.Empty;
            UpdateDisplay();
            _isProcessing = false;
        }

        _resultCoroutine = null;
    }

    private void UpdateDisplay()
    {
        if (_codeDisplayText == null) return;

        char[] slots = { '_', '_', '_', '_' };
        for (int i = 0; i < _currentInput.Length && i < 4; i++)
            slots[i] = _currentInput[i];

        _codeDisplayText.text = $"{slots[0]}  {slots[1]}  {slots[2]}  {slots[3]}";
    }
}