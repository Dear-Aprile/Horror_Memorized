using System;
using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerInteractor : MonoBehaviour
{
    [Header("상호작용 설정")]
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private float _interactDistance = 2.5f;
    [SerializeField] private LayerMask _interactLayer = ~(1 << 2); // Ignore Raycast 제외 전체 감지

    // 다음 단계에서 화면 UI("[E] 문 열기")가 구독할 이벤트
    public event Action<string> OnPromptChanged;

    private PlayerInputHandler _input;
    private IInteractable _currentTarget;
    private string _lastPrompt = string.Empty;

    private void Awake()
    {
        _input = GetComponent<PlayerInputHandler>();
    }

    private void OnEnable()
    {
        _input.OnInteractPressed += TryInteract;
    }

    private void OnDisable()
    {
        _input.OnInteractPressed -= TryInteract;
    }

    private void Update()
    {
        CheckForInteractable();
    }

    private void CheckForInteractable()
    {
        Ray ray = new Ray(_cameraTransform.position, _cameraTransform.forward);
        IInteractable detected = null;

        if (Physics.Raycast(ray, out RaycastHit hit, _interactDistance, _interactLayer))
        {
            // 콜라이더는 자식(DoorMesh)에, 스크립트는 부모(DoorPivot)에 있어도 찾도록 InParent 사용
            detected = hit.collider.GetComponentInParent<IInteractable>();
        }

        _currentTarget = detected;

        // 안내 문구가 실제로 바뀔 때만 이벤트 발행 및 로그 출력
        string newPrompt = _currentTarget != null ? _currentTarget.InteractionPrompt : string.Empty;
        if (newPrompt != _lastPrompt)
        {
            _lastPrompt = newPrompt;
            OnPromptChanged?.Invoke(newPrompt);

            if (!string.IsNullOrEmpty(newPrompt))
                Debug.Log($"상호작용 가능: {newPrompt}");
        }
    }

    private void TryInteract()
    {
        if (_currentTarget == null) return;
        _currentTarget.Interact();
    }
}