using System;
using UnityEngine;

public class LockedDrawer : MonoBehaviour, IInteractable
{
    [Header("자물쇠 서랍 설정")]
    [SerializeField] private string _drawerName = "잠긴 책상 서랍";
    [SerializeField] private string _correctCode = "0940"; // 4자리 정답 비밀번호
    [SerializeField] private Vector3 _slideOffset = new Vector3(0.45f, 0f, 0f); // 서랍이 열리는 방향/거리
    [SerializeField] private float _slideSpeed = 5f;

    [Header("서랍 안에 숨겨둘 단서 오브젝트 (잠금 해제 전엔 비활성화)")]
    [SerializeField] private GameObject _hiddenContent;

    // KeypadUI가 구독할 이벤트
    public static event Action<LockedDrawer> OnKeypadRequested;

    private bool _isUnlocked = false;
    private bool _isOpen = false;
    private Vector3 _closedLocalPos;
    private Vector3 _openLocalPos;

    public string DrawerName => _drawerName;
    public string CorrectCode => _correctCode;
    public bool IsUnlocked => _isUnlocked;

    public string InteractionPrompt
    {
        get
        {
            if (!_isUnlocked) return $"[E] {_drawerName} 열기";
            return _isOpen ? "[E] 서랍 닫기" : "[E] 서랍 열기";
        }
    }

    private void Awake()
    {
        _closedLocalPos = transform.localPosition;
        _openLocalPos = _closedLocalPos + _slideOffset;

        // 잠겨 있는 동안에는 벽 너머로 실수로 클릭되지 않도록 숨김 처리
        if (_hiddenContent != null)
            _hiddenContent.SetActive(false);
    }

    private void Update()
    {
        Vector3 targetPos = _isOpen ? _openLocalPos : _closedLocalPos;
        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPos,
            Time.deltaTime * _slideSpeed
        );
    }

    public void Interact()
    {
        if (!_isUnlocked)
        {
            OnKeypadRequested?.Invoke(this);
            return;
        }

        _isOpen = !_isOpen;
    }

    public void UnlockAndOpen()
    {
        _isUnlocked = true;
        _isOpen = true;

        if (_hiddenContent != null)
            _hiddenContent.SetActive(true);

        Debug.Log($"[자물쇠 해제] {_drawerName}이(가) 열렸습니다!");
    }
}