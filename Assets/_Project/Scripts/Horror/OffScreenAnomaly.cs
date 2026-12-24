using UnityEngine;

public class OffScreenAnomaly : MonoBehaviour
{
    [Header("감지 설정")]
    [SerializeField] private Camera _playerCamera; // 비워두면 Main Camera 자동 연결
    [SerializeField] private bool _armOnStart = false;       // 테스트용: 시작부터 발동 대기
    [SerializeField] private bool _requireSeenFirst = true;  // 먼저 원래 모습을 한 번 본 뒤에만 변화
    [SerializeField] private float _maxSeeDistance = 10f;    // '봤다'고 인정할 최대 거리
    [SerializeField] private float _minSnapDistance = 1.8f;  // 코앞에서 갑자기 바뀌는 어색함 방지

    [Header("변화할 위치 / 회전 (원래 상태에서 더해질 값)")]
    [SerializeField] private Vector3 _positionOffset = new Vector3(0f, 0f, -1.2f);
    [SerializeField] private Vector3 _rotationOffsetEuler = new Vector3(0f, 180f, 0f);

    [Header("선택: 변화 순간 재생할 효과음")]
    [SerializeField] private AudioClip _anomalySfx;
    [SerializeField][Range(0f, 1f)] private float _sfxVolume = 0.6f;

    private bool _isArmed = false;
    private bool _hasBeenSeen = false;
    private bool _hasTriggered = false;

    private void Awake()
    {
        if (_playerCamera == null)
            _playerCamera = Camera.main;

        if (_armOnStart)
            _isArmed = true;
    }

    private void Update()
    {
        if (_hasTriggered || _playerCamera == null) return;

        // 1. 아직 원래 모습을 본 적이 없다면, 플레이어 시야 중앙에 들어왔는지 체크
        if (!_hasBeenSeen && IsClearlySeenByPlayer())
        {
            _hasBeenSeen = true;
        }

        // 2. 발동 대기(_isArmed) 상태가 아니면 여기서 종료
        if (!_isArmed) return;

        // 3. 먼저 보도록 설정했는데 아직 못 봤다면 대기
        if (_requireSeenFirst && !_hasBeenSeen) return;

        // 4. 플레이어 시야에서 완전히 벗어났거나 벽에 가려졌을 때 순간 변화!
        float dist = Vector3.Distance(_playerCamera.transform.position, transform.position);
        if (dist >= _minSnapDistance && (!IsInCameraMargin() || !HasLineOfSight()))
        {
            ExecuteAnomaly();
        }
    }

    // UnityEvent(HorrorTriggerZone 등)에서 호출해 이상현상을 발동 대기 상태로 전환
    [ContextMenu("이상현상 발동 대기(Arm)")]
    public void ArmAnomaly()
    {
        if (_hasTriggered) return;
        _isArmed = true;
        Debug.Log($"[공포 연출 대기] {name}: 플레이어가 눈을 돌리면 변화합니다.");
    }

    private void ExecuteAnomaly()
    {
        _hasTriggered = true;

        transform.position += _positionOffset;
        transform.rotation *= Quaternion.Euler(_rotationOffsetEuler);

        if (_anomalySfx != null)
            AudioSource.PlayClipAtPoint(_anomalySfx, transform.position, _sfxVolume);

        Debug.Log($"[시야 밖 이상현상 발동!] {name}의 위치/방향이 변했습니다.");
    }

    // 플레이어가 화면 안쪽에서 실제로 이 물체를 똑바로 봤는지 검사
    private bool IsClearlySeenByPlayer()
    {
        Vector3 vp = _playerCamera.WorldToViewportPoint(transform.position);
        bool inCenterView = vp.z > 0.5f && vp.z <= _maxSeeDistance
                            && vp.x >= 0.15f && vp.x <= 0.85f
                            && vp.y >= 0.15f && vp.y <= 0.85f;

        return inCenterView && HasLineOfSight();
    }

    // 주변 시야(여백 포함) 안에라도 걸려 있는지 검사
    private bool IsInCameraMargin()
    {
        Vector3 vp = _playerCamera.WorldToViewportPoint(transform.position);
        return vp.z > 0f
               && vp.x >= -0.15f && vp.x <= 1.15f
               && vp.y >= -0.15f && vp.y <= 1.15f;
    }

    // 카메라와 물체 사이에 벽·바닥이 가로막고 있는지 검사
    private bool HasLineOfSight()
    {
        Vector3 camPos = _playerCamera.transform.position;
        Vector3 targetPos = transform.position + Vector3.up * 1.0f; // 삼각대 상단(눈높이) 기준

        if (Physics.Linecast(camPos, targetPos, out RaycastHit hit))
        {
            return hit.transform == transform || hit.transform.IsChildOf(transform);
        }

        return true;
    }
}