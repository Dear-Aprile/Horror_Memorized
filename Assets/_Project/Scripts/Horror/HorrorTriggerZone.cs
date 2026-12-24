using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class HorrorTriggerZone : MonoBehaviour
{
    [Header("발동 조건")]
    [SerializeField] private bool _triggerOnce = true;

    [Header("선택: 특정 기억을 해결한 뒤에만 발동하게 할 때 연결")]
    [SerializeField] private DeductionManager _deductionManager;
    [SerializeField] private MemoryData _requiredSolvedMemory;

    [Header("선택: 구역 진입 시 재생할 공포 효과음")]
    [SerializeField] private AudioClip _triggerSfx;

    [Header("발동 시 실행할 연출 목록 (Inspector에서 +로 연결)")]
    [SerializeField] private UnityEvent _onTriggered;

    private bool _hasTriggered = false;

    private void Awake()
    {
        // 실수로 Is Trigger를 안 켜도 자동으로 켜줌
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_triggerOnce && _hasTriggered) return;

        // 태그 세팅 실수를 막기 위해 PlayerStateManager 컴포넌트로 플레이어 판별
        if (other.GetComponent<PlayerStateManager>() == null) return;

        if (_requiredSolvedMemory != null && _deductionManager != null)
        {
            if (!_deductionManager.IsMemorySolved(_requiredSolvedMemory))
                return;
        }

        _hasTriggered = true;

        if (_triggerSfx != null)
            AudioSource.PlayClipAtPoint(_triggerSfx, transform.position);

        _onTriggered?.Invoke();
    }
}