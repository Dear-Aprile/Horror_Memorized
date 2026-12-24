using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerStateManager))]
[RequireComponent(typeof(PlayerInputHandler))]
public class ObjectInspector : MonoBehaviour
{
    [Header("필수 연결 대상")]
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private Transform _inspectPoint;

    [Header("조작 감도 설정")]
    [SerializeField] private float _moveSpeed = 12f;
    [SerializeField] private float _rotateSpeed = 0.35f;

    [Header("확대 관찰 기본 안내")]
    [SerializeField] private string _defaultInspectPrompt = "[마우스] 돌려보기  |  [우클릭] 내려놓기";

    // InteractionUI가 구독해 확대 관찰 중 핫스팟 안내 문구를 띄우는 이벤트
    public event Action<string> OnInspectPromptChanged;

    private PlayerStateManager _stateManager;
    private PlayerInputHandler _input;

    private InspectableItem _currentItem;
    private Transform _originalParent;
    private Vector3 _originalPosition;
    private Quaternion _originalRotation;

    private readonly List<Collider> _normalColliders = new List<Collider>();
    private InspectHotspot[] _itemHotspots;
    private InspectHotspot _currentHotspot;
    private string _lastPrompt = string.Empty;

    private void Awake()
    {
        _stateManager = GetComponent<PlayerStateManager>();
        _input = GetComponent<PlayerInputHandler>();
    }

    private void OnEnable()
    {
        InspectableItem.OnInspectRequested += StartInspect;
        _input.OnInspectExitPressed += EndInspect;
        _input.OnInspectConfirmPressed += TryConfirmHotspot;
    }

    private void OnDisable()
    {
        InspectableItem.OnInspectRequested -= StartInspect;
        _input.OnInspectExitPressed -= EndInspect;
        _input.OnInspectConfirmPressed -= TryConfirmHotspot;
    }

    private void Update()
    {
        if (_currentItem == null) return;

        // 1. 카메라 앞 InspectPoint로 부드럽게 이동
        _currentItem.transform.position = Vector3.Lerp(
            _currentItem.transform.position,
            _inspectPoint.position,
            Time.deltaTime * _moveSpeed
        );

        // 2. 카메라 축 기준 360도 회전
        Vector2 rotateInput = _input.InspectRotateInput;
        if (rotateInput.sqrMagnitude > 0.001f)
        {
            _currentItem.transform.Rotate(_cameraTransform.up, -rotateInput.x * _rotateSpeed, Space.World);
            _currentItem.transform.Rotate(_cameraTransform.right, rotateInput.y * _rotateSpeed, Space.World);
        }

        // 3. 중앙 시선에 핫스팟이 들어왔는지 실시간 검사
        CheckHotspot();
    }

    private void StartInspect(InspectableItem item)
    {
        if (_currentItem != null || _stateManager.CurrentState != PlayerState.Explore) return;

        _currentItem = item;
        _originalParent = item.transform.parent;
        _originalPosition = item.transform.position;
        _originalRotation = item.transform.rotation;

        // 일반 콜라이더는 끄고, 핫스팟 전용 트리거 콜라이더만 켭니다.
        _normalColliders.Clear();
        foreach (Collider col in item.GetComponentsInChildren<Collider>())
        {
            if (col.GetComponent<InspectHotspot>() == null)
            {
                col.enabled = false;
                _normalColliders.Add(col);
            }
        }

        _itemHotspots = item.GetComponentsInChildren<InspectHotspot>();
        foreach (InspectHotspot hotspot in _itemHotspots)
            hotspot.SetDetectable(true);

        item.transform.SetParent(null);
        _stateManager.SetState(PlayerState.Inspect);
        UpdateInspectPrompt(_defaultInspectPrompt);
    }

    private void EndInspect()
    {
        if (_currentItem == null) return;

        _currentItem.transform.SetParent(_originalParent);
        _currentItem.transform.position = _originalPosition;
        _currentItem.transform.rotation = _originalRotation;

        foreach (Collider col in _normalColliders)
            col.enabled = true;
        _normalColliders.Clear();

        if (_itemHotspots != null)
        {
            foreach (InspectHotspot hotspot in _itemHotspots)
                hotspot.SetDetectable(false);
        }

        _currentItem = null;
        _itemHotspots = null;
        _currentHotspot = null;

        UpdateInspectPrompt(string.Empty);
        _stateManager.SetState(PlayerState.Explore);
    }

    private void CheckHotspot()
    {
        Ray ray = new Ray(_cameraTransform.position, _cameraTransform.forward);
        RaycastHit[] hits = Physics.RaycastAll(ray, 2f, ~0, QueryTriggerInteraction.Collide);

        InspectHotspot detected = null;
        Vector3 toCamera = (_cameraTransform.position - _currentItem.transform.position).normalized;

        foreach (RaycastHit hit in hits)
        {
            InspectHotspot hotspot = hit.collider.GetComponent<InspectHotspot>();
            if (hotspot == null || !hotspot.transform.IsChildOf(_currentItem.transform)) continue;

            // 물체 중심에서 핫스팟으로 향하는 방향과 카메라 방향의 내적(Dot) 검사
            // 0.35 미만이면 반대편(뒷면)에 가려져 있으므로 감지 차단
            Vector3 offset = hotspot.transform.position - _currentItem.transform.position;
            if (offset.sqrMagnitude > 0.00001f && Vector3.Dot(offset.normalized, toCamera) < 0.35f)
                continue;

            detected = hotspot;
            break;
        }

        _currentHotspot = detected;
        string prompt = _currentHotspot != null ? _currentHotspot.HotspotPrompt : _defaultInspectPrompt;
        UpdateInspectPrompt(prompt);
    }

    private void TryConfirmHotspot()
    {
        if (_currentHotspot == null || _currentHotspot.IsDiscovered) return;

        _currentHotspot.Discover();
        UpdateInspectPrompt(_currentHotspot.HotspotPrompt);
    }

    private void UpdateInspectPrompt(string newPrompt)
    {
        if (newPrompt == _lastPrompt) return;
        _lastPrompt = newPrompt;
        OnInspectPromptChanged?.Invoke(newPrompt);
    }
}