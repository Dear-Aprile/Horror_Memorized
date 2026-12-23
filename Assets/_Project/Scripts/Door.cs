using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [Header("문 설정")]
    [SerializeField] private float _openAngle = -90f; // 바깥쪽(+Z)으로 열리는 각도
    [SerializeField] private float _openSpeed = 4f;   // 열리는 부드러운 속도
    [SerializeField] private bool _isLocked = false;  // 잠금 여부

    [Header("안내 문구")]
    [SerializeField] private string _lockedPrompt = "잠겨 있다.";

    private bool _isOpen = false;
    private Quaternion _closedRotation;
    private Quaternion _openRotation;

    public string InteractionPrompt
    {
        get
        {
            if (_isLocked) return _lockedPrompt;
            return _isOpen ? "[E] 문 닫기" : "[E] 문 열기";
        }
    }

    private void Awake()
    {
        _closedRotation = transform.localRotation;
        _openRotation = _closedRotation * Quaternion.Euler(0f, _openAngle, 0f);
    }

    private void Update()
    {
        Quaternion targetRotation = _isOpen ? _openRotation : _closedRotation;
        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            targetRotation,
            Time.deltaTime * _openSpeed
        );
    }

    public void Interact()
    {
        if (_isLocked)
        {
            Debug.Log("문이 굳게 잠겨 있습니다.");
            return;
        }

        _isOpen = !_isOpen;
    }

    // 추후 추리(모순 돌파) 성공 시 호출할 잠금 해제 함수
    public void Unlock()
    {
        _isLocked = false;
    }
}