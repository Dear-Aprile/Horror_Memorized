using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeductionUI : MonoBehaviour
{
    [Header("핵심 시스템 연결")]
    [SerializeField] private PlayerStateManager _stateManager;
    [SerializeField] private PlayerInputHandler _input;
    [SerializeField] private DeductionManager _deductionManager;

    [Header("수첩 UI 패널 및 목록")]
    [SerializeField] private GameObject _notebookPanel;
    [SerializeField] private Transform _memoryListParent;
    [SerializeField] private Transform _clueListParent;
    [SerializeField] private Button _slotButtonPrefab;

    [Header("상세 텍스트 및 버튼")]
    [SerializeField] private TMP_Text _memoryDetailText;
    [SerializeField] private TMP_Text _clueDetailText;
    [SerializeField] private TMP_Text _feedbackText;
    [SerializeField] private Button _contradictButton;

    private MemoryData _selectedMemory;
    private ClueData _selectedClue;

    private void Awake()
    {
        if (_notebookPanel != null)
            _notebookPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (_input != null)
            _input.OnNotebookTogglePressed += ToggleNotebook;

        if (_contradictButton != null)
            _contradictButton.onClick.AddListener(OnClickContradict);
    }

    private void OnDisable()
    {
        if (_input != null)
            _input.OnNotebookTogglePressed -= ToggleNotebook;

        if (_contradictButton != null)
            _contradictButton.onClick.RemoveListener(OnClickContradict);
    }

    private void ToggleNotebook()
    {
        if (_stateManager.CurrentState == PlayerState.Explore)
        {
            OpenNotebook();
        }
        else if (_stateManager.CurrentState == PlayerState.Deduce)
        {
            CloseNotebook();
        }
    }

    private void OpenNotebook()
    {
        _stateManager.SetState(PlayerState.Deduce);
        _notebookPanel.SetActive(true);
        _feedbackText.text = "모순이 의심되는 기억과 현장 단서를 선택한 뒤 [모순 제기]를 누르세요.";
        RefreshUI();
    }

    private void CloseNotebook()
    {
        _notebookPanel.SetActive(false);
        _stateManager.SetState(PlayerState.Explore);
    }

    private void RefreshUI()
    {
        RebuildMemoryList();
        RebuildClueList();
        UpdateDetailTexts();
    }

    private void RebuildMemoryList()
    {
        ClearChildren(_memoryListParent);

        foreach (MemoryData memory in _deductionManager.Memories)
        {
            Button btn = Instantiate(_slotButtonPrefab, _memoryListParent);
            TMP_Text label = btn.GetComponentInChildren<TMP_Text>();

            bool isSolved = _deductionManager.IsMemorySolved(memory);
            string prefix = (_selectedMemory == memory) ? "▶ " : "";
            string status = isSolved ? "[진실 해금] " : "";
            label.text = $"{prefix}{status}{memory.MemoryTitle}";

            MemoryData captured = memory;
            btn.onClick.AddListener(() =>
            {
                _selectedMemory = captured;
                RefreshUI();
            });
        }

        // 아직 아무 기억도 안 골랐으면 첫 번째 기억 자동 선택
        if (_selectedMemory == null && _deductionManager.Memories.Count > 0)
        {
            _selectedMemory = _deductionManager.Memories[0];
            RebuildMemoryList();
        }
    }

    private void RebuildClueList()
    {
        ClearChildren(_clueListParent);

        foreach (ClueData clue in _deductionManager.CollectedClues)
        {
            Button btn = Instantiate(_slotButtonPrefab, _clueListParent);
            TMP_Text label = btn.GetComponentInChildren<TMP_Text>();

            string prefix = (_selectedClue == clue) ? "▶ " : "";
            label.text = $"{prefix}{clue.ClueName}";

            ClueData captured = clue;
            btn.onClick.AddListener(() =>
            {
                _selectedClue = captured;
                RefreshUI();
            });
        }
    }

    private void UpdateDetailTexts()
    {
        if (_selectedMemory == null)
        {
            _memoryDetailText.text = "기록된 기억이 없습니다.";
        }
        else if (_deductionManager.IsMemorySolved(_selectedMemory))
        {
            // 거짓 문장에 취소선(<s>) + 아래에 진짜 기억 강조 출력
            _memoryDetailText.text =
                $"<color=#888888><s>{_selectedMemory.FalseStatement}</s></color>\n\n" +
                $"<color=#7FFFD4>[되살아난 진실]\n{_selectedMemory.TrueStatement}</color>";
        }
        else
        {
            _memoryDetailText.text = $"[내 기억 속 기록]\n{_selectedMemory.FalseStatement}";
        }

        if (_selectedClue == null)
        {
            _clueDetailText.text = _deductionManager.CollectedClues.Count == 0
                ? "아직 수집한 단서가 없습니다. 현장을 조사하세요."
                : "위 목록에서 단서를 선택하세요.";
        }
        else
        {
            _clueDetailText.text = $"[{_selectedClue.ClueName}]\n{_selectedClue.Description}";
        }

        // 기억과 단서가 모두 선택됐고, 아직 풀리지 않은 기억일 때만 버튼 활성화
        bool canSubmit = _selectedMemory != null
                         && _selectedClue != null
                         && !_deductionManager.IsMemorySolved(_selectedMemory);
        _contradictButton.interactable = canSubmit;
    }

    private void OnClickContradict()
    {
        if (_selectedMemory == null || _selectedClue == null) return;

        bool isCorrect = _deductionManager.TrySolveMemory(_selectedMemory, _selectedClue);
        if (isCorrect)
        {
            _feedbackText.text = "<color=#7FFFD4>기억의 모순을 밝혀냈습니다! 어디선가 잠금 해제되는 소리가 들립니다...</color>";
            RefreshUI();
        }
        else
        {
            _feedbackText.text = "<color=#FF7777>이 단서는 선택한 기억과 모순되지 않습니다. 다른 단서를 대조해 보세요.</color>";
        }
    }

    private void ClearChildren(Transform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }
    }
}