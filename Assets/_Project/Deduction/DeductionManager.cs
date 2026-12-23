using System;
using System.Collections.Generic;
using UnityEngine;

public class DeductionManager : MonoBehaviour
{
    [Header("게임 시작 시 수첩에 적혀있는 초기 기억 목록")]
    [SerializeField] private List<MemoryData> _memories = new List<MemoryData>();

    [Header("런타임 진행 상황 (Play 중 Inspector에서 실시간 확인용)")]
    [SerializeField] private List<ClueData> _collectedClues = new List<ClueData>();
    [SerializeField] private List<MemoryData> _solvedMemories = new List<MemoryData>();

    // 다음 단계(수첩 UI, 자막 UI, 문 잠금 해제)가 구독할 이벤트들
    public event Action<ClueData> OnClueCollected;
    public event Action<MemoryData> OnMemorySolved;

    public IReadOnlyList<MemoryData> Memories => _memories;
    public IReadOnlyList<ClueData> CollectedClues => _collectedClues;

    private void OnEnable()
    {
        // 어떤 물건이든 조사(E)하면 자동으로 단서인지 확인하고 수집
        InspectableItem.OnInspectRequested += HandleItemInspected;
    }

    private void OnDisable()
    {
        InspectableItem.OnInspectRequested -= HandleItemInspected;
    }

    private void HandleItemInspected(InspectableItem item)
    {
        if (item == null || item.ClueData == null) return;
        CollectClue(item.ClueData);
    }

    public void CollectClue(ClueData clue)
    {
        if (clue == null || _collectedClues.Contains(clue)) return;

        _collectedClues.Add(clue);
        OnClueCollected?.Invoke(clue);

        Debug.Log($"[단서 등록 완료] {clue.ClueName}");
        if (!string.IsNullOrEmpty(clue.MonologueText))
            Debug.Log($"[강민혁 독백] \"{clue.MonologueText}\"");
    }

    // [M2-3] 수첩 UI에서 [모순 제기] 버튼을 눌렀을 때 호출할 핵심 판정 함수
    public bool TrySolveMemory(MemoryData memory, ClueData selectedClue)
    {
        if (memory == null || selectedClue == null) return false;
        if (IsMemorySolved(memory)) return false;

        if (memory.ContradictingClue == selectedClue)
        {
            _solvedMemories.Add(memory);
            OnMemorySolved?.Invoke(memory);
            Debug.Log($"[기억 모순 돌파!] {memory.MemoryTitle} → 진짜 기억 해금");
            return true;
        }

        Debug.Log("[추리 실패] 이 단서는 해당 기억과 모순되지 않습니다.");
        return false;
    }

    public bool IsMemorySolved(MemoryData memory)
    {
        return _solvedMemories.Contains(memory);
    }
}