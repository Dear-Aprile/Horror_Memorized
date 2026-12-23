using UnityEngine;

// 이 스크립트를 붙일 때 필수 컴포넌트 2개가 자동으로 같이 붙도록 강제
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputHandler))]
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

    private CharacterController _controller;
    private PlayerInputHandler _input;

    private float _xRotation = 0f;      // 카메라 상하 회전 각도 저장
    private float _verticalVelocity = 0f; // 중력 낙하 속도 저장

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _input = GetComponent<PlayerInputHandler>();
    }

    private void OnEnable()
    {
        // 입력 담당의 '손전등 버튼 눌림' 이벤트 구독
        _input.OnFlashlightPressed += ToggleFlashlight;
    }

    private void OnDisable()
    {
        // 구독 해제
        _input.OnFlashlightPressed -= ToggleFlashlight;
    }

    private void Start()
    {
        // 게임 시작 시 마우스 커서를 화면 중앙에 고정하고 숨김
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleLook();
        HandleMove();
    }

    private void HandleLook()
    {
        Vector2 look = _input.LookInput;

        // 마우스 Delta는 이미 '이번 프레임에 움직인 픽셀량'이므로 Time.deltaTime을 곱하지 않습니다.
        float mouseX = look.x * _mouseSensitivity;
        float mouseY = look.y * _mouseSensitivity;

        // 1. 상하 시점: 카메라만 위아래로 기울이고 각도 제한 (-80도 ~ +80도)
        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, -_maxLookAngle, _maxLookAngle);
        _cameraTransform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);

        // 2. 좌우 시점: 플레이어 몸통 전체를 Y축 기준으로 회전
        transform.Rotate(Vector3.up * mouseX);
    }

    private void HandleMove()
    {
        Vector2 move = _input.MoveInput;

        // 플레이어가 현재 바라보는 방향 기준으로 앞뒤/좌우 벡터 계산
        Vector3 moveDirection = transform.right * move.x + transform.forward * move.y;

        // 대각선 이동 시 속도가 1.414배 빨라지는 현상 방지
        if (moveDirection.sqrMagnitude > 1f)
            moveDirection.Normalize();

        // 바닥에 닿아 있으면 중력 가속 초기화 (약간의 음수로 바닥 밀착 유지)
        if (_controller.isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = -2f;
        }

        // 중력 누적 적용
        _verticalVelocity += _gravity * Time.deltaTime;

        // 수평 이동 + 수직 중력을 합쳐서 CharacterController로 이동
        Vector3 finalVelocity = (moveDirection * _moveSpeed) + (Vector3.up * _verticalVelocity);
        _controller.Move(finalVelocity * Time.deltaTime);
    }

    private void ToggleFlashlight()
    {
        if (_flashlight == null) return;
        _flashlight.enabled = !_flashlight.enabled;
    }
}