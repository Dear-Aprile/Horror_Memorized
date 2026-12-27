using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputHandler))]
[RequireComponent(typeof(PlayerStateManager))] // [추가] 상태 매니저 연동
public class FirstPersonController : MonoBehaviour
{
    [Header("필수 연결 대상")]
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private Light _flashlight;

    [Header("이동 설정 (공포 게임용 차분한 걸음)")]
    [SerializeField] private float _moveSpeed = 3.5f;
    [SerializeField] private float _gravity = -9.81f;

    [Header("시점 설정")]
    [SerializeField] private float _mouseSensitivity = 0.15f;
    [SerializeField] private float _maxLookAngle = 80f;

    [Header("확대 관찰 시 손전등 자동 감광")] // [추가]
    [SerializeField] private float _inspectLightIntensity = 1.5f;

    private CharacterController _controller;
    private PlayerInputHandler _input;
    private PlayerStateManager _stateManager; // [추가]

    private float _xRotation = 0f;
    private float _verticalVelocity = 0f;

    // [추가] 확대 관찰 전 손전등 상태 복구용 변수
    private float _normalLightIntensity;
    private bool _wasFlashlightOn;
    private bool _isInspectLightActive;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _input = GetComponent<PlayerInputHandler>();
        _stateManager = GetComponent<PlayerStateManager>(); // [추가]

        if (_flashlight != null)
            _normalLightIntensity = _flashlight.intensity; // 원래 밝기(30) 기억

        _mouseSensitivity = GameSettings.MouseSensitivity;
    }

    private void OnEnable()
    {
        _input.OnFlashlightPressed += ToggleFlashlight;
        _stateManager.OnStateChanged += HandleStateChanged; // [추가] 상태 변경 구독
    }

    private void OnDisable()
    {
        _input.OnFlashlightPressed -= ToggleFlashlight;
        _stateManager.OnStateChanged -= HandleStateChanged; // [추가]
    }

    // [참고] 마우스 커서 제어는 이제 PlayerStateManager가 전담하므로 Start()에서 제거했습니다.

    private void Update()
    {
        if (_stateManager.CurrentState != PlayerState.Explore) return; // [추가]

        HandleLook();
        HandleMove();
    }

    private void HandleLook()
    {
        Vector2 look = _input.LookInput;

        float mouseX = look.x * _mouseSensitivity;
        float mouseY = look.y * _mouseSensitivity;

        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, -_maxLookAngle, _maxLookAngle);
        _cameraTransform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);
    }

    private void HandleMove()
    {
        Vector2 move = _input.MoveInput;

        Vector3 moveDirection = transform.right * move.x + transform.forward * move.y;
        if (moveDirection.sqrMagnitude > 1f)
            moveDirection.Normalize();

        if (_controller.isGrounded && _verticalVelocity < 0f)
            _verticalVelocity = -2f;

        _verticalVelocity += _gravity * Time.deltaTime;

        Vector3 finalVelocity = (moveDirection * _moveSpeed) + (Vector3.up * _verticalVelocity);
        _controller.Move(finalVelocity * Time.deltaTime);
    }

    private void ToggleFlashlight()
    {
        if (_flashlight == null) return;
        _flashlight.enabled = !_flashlight.enabled;
    }

    // [추가] Inspect 진입 시 눈뽕 방지 자동 감광, 복귀 시 원래 밝기·상태 복원
    private void HandleStateChanged(PlayerState state)
    {
        if (_flashlight == null) return;

        if (state == PlayerState.Inspect)
        {
            _wasFlashlightOn = _flashlight.enabled;
            _isInspectLightActive = true;
            _flashlight.enabled = true;
            _flashlight.intensity = _inspectLightIntensity;
        }
        else if (_isInspectLightActive)
        {
            _isInspectLightActive = false;
            _flashlight.intensity = _normalLightIntensity;
            _flashlight.enabled = _wasFlashlightOn;
        }
    }

    public void SetMouseSensitivity(float value) => _mouseSensitivity = value;
}