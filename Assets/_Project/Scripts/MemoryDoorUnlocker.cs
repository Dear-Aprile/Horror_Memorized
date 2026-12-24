using UnityEngine;

[RequireComponent(typeof(Door))]
public class MemoryDoorUnlocker : MonoBehaviour
{
    [Header("연결 설정")]
    [SerializeField] private DeductionManager _deductionManager;
    [SerializeField] private MemoryData _requiredMemory;

    private Door _door;

    private void Awake()
    {
        _door = GetComponent<Door>();
    }

    private void OnEnable()
    {
        if (_deductionManager != null)
            _deductionManager.OnMemorySolved += HandleMemorySolved;
    }

    private void OnDisable()
    {
        if (_deductionManager != null)
            _deductionManager.OnMemorySolved -= HandleMemorySolved;
    }

    private void HandleMemorySolved(MemoryData solvedMemory)
    {
        if (solvedMemory != _requiredMemory) return;

        _door.Unlock();
        Debug.Log($"[공간 해금] '{solvedMemory.MemoryTitle}' 해결로 문 잠금이 해제되었습니다!");
    }
}