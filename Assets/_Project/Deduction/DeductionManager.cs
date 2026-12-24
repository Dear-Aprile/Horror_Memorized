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

    public event Action<ClueData> OnClueCollected;
    public event Action<MemoryData> OnMemorySolved;

    public IReadOnlyList<MemoryData> Memories => _memories;
    public IReadOnlyList<ClueData> CollectedClues => _collectedClues;

    private void OnEnable()
    {
        InspectableItem.OnInspectRequested += HandleItemInspected;
        InspectHotspot.OnHotspotDiscovered += CollectClue; // [추가] 3D 핫스팟 발견 시 수집
    }

    private void OnDisable()
    {
        InspectableItem.OnInspectRequested -= HandleItemInspected;
        InspectHotspot.OnHotspotDiscovered -= CollectClue; // [추가]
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
    }

    public bool TrySolveMemory(MemoryData memory, ClueData selectedClue)
    {
        if (memory == null || selectedClue == null) return false;
        if (IsMemorySolved(memory)) return false;

        if (memory.ContradictingClue == selectedClue)
        {
            _solvedMemories.Add(memory);

            if (memory.NextMemory != null && !_memories.Contains(memory.NextMemory))
            {
                _memories.Add(memory.NextMemory);
                Debug.Log($"[새 기억 해금] {memory.NextMemory.MemoryTitle}");
            }

            OnMemorySolved?.Invoke(memory);
            Debug.Log($"[기억 모순 돌파!] {memory.MemoryTitle}");
            return true;
        }

        return false;
    }

    public bool IsMemorySolved(MemoryData memory)
    {
        return _solvedMemories.Contains(memory);
    }
}