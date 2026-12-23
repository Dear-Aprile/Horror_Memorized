using UnityEngine;

[RequireComponent(typeof(PlayerStateManager))]
[RequireComponent(typeof(PlayerInputHandler))]
public class ObjectInspector : MonoBehaviour
{
    [Header("필수 연결 대상")]
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private Transform _inspectPoint; // 물건이 떠 있을 카메라 앞 위치

    [Header("조작 감도 설정")]
    [SerializeField] private float _moveSpeed = 12f;
    [SerializeField] private float _rotateSpeed = 0.35f;

    private PlayerStateManager _stateManager;
    private PlayerInputHandler _input;

    private InspectableItem _currentItem;
    private Transform _originalParent;
    private Vector3 _originalPosition;
    private Quaternion _originalRotation;
    private Collider[] _itemColliders;

    private void Awake()
    {
        _stateManager = GetComponent<PlayerStateManager>();
        _input = GetComponent<PlayerInputHandler>();
    }

    private void OnEnable()
    {
        InspectableItem.OnInspectRequested += StartInspect;
        _input.OnInspectExitPressed += EndInspect;
    }

    private void OnDisable()
    {
        InspectableItem.OnInspectRequested -= StartInspect;
        _input.OnInspectExitPressed -= EndInspect;
    }

    private void Update()
    {
        if (_currentItem == null) return;

        // 1. 물건을 카메라 앞 InspectPoint 위치로 부드럽게 이동
        _currentItem.transform.position = Vector3.Lerp(
            _currentItem.transform.position,
            _inspectPoint.position,
            Time.deltaTime * _moveSpeed
        );

        // 2. 마우스 이동량으로 카메라 시선 기준 360도 회전 (Space.World + 카메라 축)
        Vector2 rotateInput = _input.InspectRotateInput;
        if (rotateInput.sqrMagnitude > 0.001f)
        {
            _currentItem.transform.Rotate(_cameraTransform.up, -rotateInput.x * _rotateSpeed, Space.World);
            _currentItem.transform.Rotate(_cameraTransform.right, rotateInput.y * _rotateSpeed, Space.World);
        }
    }

    private void StartInspect(InspectableItem item)
    {
        if (_currentItem != null || _stateManager.CurrentState != PlayerState.Explore) return;

        _currentItem = item;

        // 제자리로 돌려놓기 위해 원래 위치·회전·부모 저장
        _originalParent = item.transform.parent;
        _originalPosition = item.transform.position;
        _originalRotation = item.transform.rotation;

        // 들고 있는 동안 플레이어나 벽과 물리 충돌하지 않도록 콜라이더 임시 해제
        _itemColliders = item.GetComponentsInChildren<Collider>();
        foreach (Collider col in _itemColliders)
            col.enabled = false;

        item.transform.SetParent(null);

        // 상태를 Inspect로 전환 (이동·시점 자동 잠금, Inspect 맵 활성화)
        _stateManager.SetState(PlayerState.Inspect);
        Debug.Log($"[확대 관찰 시작] {item.ItemName} (마우스: 회전 / 우클릭: 내려놓기)");
    }

    private void EndInspect()
    {
        if (_currentItem == null) return;

        // 원래 자리와 회전, 콜라이더 원상 복구
        _currentItem.transform.SetParent(_originalParent);
        _currentItem.transform.position = _originalPosition;
        _currentItem.transform.rotation = _originalRotation;

        foreach (Collider col in _itemColliders)
            col.enabled = true;

        _currentItem = null;
        _itemColliders = null;

        // 다시 자유 탐색 상태로 복귀
        _stateManager.SetState(PlayerState.Explore);
    }
}