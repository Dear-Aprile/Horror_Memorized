using System;
using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler))]
[RequireComponent(typeof(PlayerStateManager))]
public class PlayerInteractor : MonoBehaviour
{
    [Header("상호작용 설정")]
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private float _interactDistance = 2.5f;
    [SerializeField] private LayerMask _interactLayer = ~(1 << 2);

    public event Action<string> OnPromptChanged;

    private PlayerInputHandler _input;
    private PlayerStateManager _stateManager; // [추가]
    private IInteractable _currentTarget;
    private string _lastPrompt = string.Empty;

    private void Awake()
    {
        _input = GetComponent<PlayerInputHandler>();
        _stateManager = GetComponent<PlayerStateManager>(); // [추가]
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
        // [추가] 탐색(Explore) 상태가 아니면 감지 중단 및 안내 문구 숨김
        if (_stateManager.CurrentState != PlayerState.Explore)
        {
            ClearTarget();
            return;
        }

        CheckForInteractable();
    }

    private void CheckForInteractable()
    {
        Ray ray = new Ray(_cameraTransform.position, _cameraTransform.forward);
        IInteractable detected = null;

        if (Physics.Raycast(ray, out RaycastHit hit, _interactDistance, _interactLayer))
        {
            detected = hit.collider.GetComponentInParent<IInteractable>();
        }

        _currentTarget = detected;
        UpdatePrompt(_currentTarget != null ? _currentTarget.InteractionPrompt : string.Empty);
    }

    private void ClearTarget()
    {
        _currentTarget = null;
        UpdatePrompt(string.Empty);
    }

    private void UpdatePrompt(string newPrompt)
    {
        if (newPrompt == _lastPrompt) return;

        _lastPrompt = newPrompt;
        OnPromptChanged?.Invoke(newPrompt);
    }

    private void TryInteract()
    {
        if (_stateManager.CurrentState != PlayerState.Explore) return;
        if (_currentTarget == null) return;
        _currentTarget.Interact();
    }
}