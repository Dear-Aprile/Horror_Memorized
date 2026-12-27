using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class CutsceneManager : MonoBehaviour
{
    [Header("핵심 시스템 연결")]
    [SerializeField] private PlayerStateManager _stateManager;
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private DeductionManager _deductionManager;
    [SerializeField] private MonologueUI _monologueUI;
    [SerializeField] private GameObject _notebookPanel;

    [Header("오프닝 컷씬 (Timeline + Cinemachine)")]
    [SerializeField] private bool _playOpeningOnStart = true;
    [SerializeField] private PlayableDirector _openingDirector;
    [SerializeField] private GameObject _openingCameraObj;
    [SerializeField] private string _openingMonologue = "철거 하루 전... 3년 전 내가 덮어둔 기록이 아직 이곳에 남아 있다.";

    [Header("엔딩 컷씬 & 최종 기억 연결")]
    [SerializeField] private MemoryData _finalMemory; // 최종 기억 (Memory_Act3_Truth)
    [SerializeField] private PlayableDirector _endingDirector;
    [SerializeField] private GameObject _endingCameraObj;
    [SerializeField] private string _endingMonologue = "더는 도망치지 않겠다. 이 필름을 들고... 이제 끝낼 시간이다.";
    [SerializeField] private float _endingStartDelay = 1.8f;

    [Header("시네마 레터박스 & 엔딩 화면 UI")]
    [SerializeField] private GameObject _letterboxPanel;
    [SerializeField] private GameObject _endingPanel;
    [SerializeField] private Button _endingTitleButton;
    [SerializeField] private string _titleSceneName = "Title";

    private Behaviour _cinemachineBrain;
    private Vector3 _originalCamLocalPos;
    private Quaternion _originalCamLocalRot;
    private bool _endingTriggered;

    private void Awake()
    {
        if (_cameraTransform != null)
        {
            _originalCamLocalPos = _cameraTransform.localPosition;
            _originalCamLocalRot = _cameraTransform.localRotation;

            // Cinemachine 2 / 3 버전에 관계없이 Main Camera의 CinemachineBrain 자동 탐색
            foreach (Behaviour b in _cameraTransform.GetComponents<Behaviour>())
            {
                if (b.GetType().Name == "CinemachineBrain")
                {
                    _cinemachineBrain = b;
                    break;
                }
            }
        }

        SetBrainEnabled(false);
        if (_openingCameraObj != null) _openingCameraObj.SetActive(false);
        if (_endingCameraObj != null) _endingCameraObj.SetActive(false);
        if (_letterboxPanel != null) _letterboxPanel.SetActive(false);
        if (_endingPanel != null) _endingPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (_deductionManager != null)
            _deductionManager.OnMemorySolved += HandleMemorySolved;

        if (_openingDirector != null)
            _openingDirector.stopped += OnOpeningFinished;

        if (_endingDirector != null)
            _endingDirector.stopped += OnEndingFinished;

        if (_endingTitleButton != null)
            _endingTitleButton.onClick.AddListener(OnClickReturnToTitle);
    }

    private void OnDisable()
    {
        if (_deductionManager != null)
            _deductionManager.OnMemorySolved -= HandleMemorySolved;

        if (_openingDirector != null)
            _openingDirector.stopped -= OnOpeningFinished;

        if (_endingDirector != null)
            _endingDirector.stopped -= OnEndingFinished;

        if (_endingTitleButton != null)
            _endingTitleButton.onClick.RemoveListener(OnClickReturnToTitle);
    }

    private void Start()
    {
        if (_playOpeningOnStart && _openingDirector != null)
            PlayOpeningCutscene();
    }

    public void PlayOpeningCutscene()
    {
        _stateManager.SetState(PlayerState.Cutscene);
        if (_letterboxPanel != null) _letterboxPanel.SetActive(true);
        if (_openingCameraObj != null) _openingCameraObj.SetActive(true);
        SetBrainEnabled(true);

        if (_monologueUI != null && !string.IsNullOrEmpty(_openingMonologue))
            _monologueUI.ShowMonologue(_openingMonologue);

        _openingDirector.Play();
    }

    private void OnOpeningFinished(PlayableDirector director)
    {
        SetBrainEnabled(false);
        if (_openingCameraObj != null) _openingCameraObj.SetActive(false);
        if (_letterboxPanel != null) _letterboxPanel.SetActive(false);

        // 메인 카메라를 정확히 플레이어 눈높이(0, 1.65, 0)로 복귀
        if (_cameraTransform != null)
        {
            _cameraTransform.localPosition = _originalCamLocalPos;
            _cameraTransform.localRotation = _originalCamLocalRot;
        }

        _stateManager.SetState(PlayerState.Explore);
    }

    private void HandleMemorySolved(MemoryData solvedMemory)
    {
        if (_endingTriggered || _finalMemory == null || solvedMemory != _finalMemory) return;
        StartCoroutine(StartEndingAfterDelay());
    }

    // Play 중 퍼즐을 다 깨지 않고 엔딩 컷씬만 바로 확인할 수 있는 테스트 메뉴
    [ContextMenu("엔딩 컷씬 즉시 테스트")]
    public void PlayEndingCutsceneNow()
    {
        if (_endingTriggered || _endingDirector == null) return;
        _endingTriggered = true;

        if (_notebookPanel != null) _notebookPanel.SetActive(false);
        _stateManager.SetState(PlayerState.Cutscene);

        if (_letterboxPanel != null) _letterboxPanel.SetActive(true);
        if (_endingCameraObj != null) _endingCameraObj.SetActive(true);
        SetBrainEnabled(true);

        if (_monologueUI != null && !string.IsNullOrEmpty(_endingMonologue))
            _monologueUI.ShowMonologue(_endingMonologue);

        _endingDirector.Play();
    }

    private IEnumerator StartEndingAfterDelay()
    {
        yield return new WaitForSeconds(_endingStartDelay);
        PlayEndingCutsceneNow();
    }

    private void OnEndingFinished(PlayableDirector director)
    {
        if (_letterboxPanel != null) _letterboxPanel.SetActive(false);
        if (_endingPanel != null) _endingPanel.SetActive(true);

        // 엔딩 화면 버튼 클릭을 위해 커서 표시
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnClickReturnToTitle()
    {
        SceneFader.Instance.LoadScene(_titleSceneName);
    }

    private void SetBrainEnabled(bool enabled)
    {
        if (_cinemachineBrain != null)
            _cinemachineBrain.enabled = enabled;
    }
}