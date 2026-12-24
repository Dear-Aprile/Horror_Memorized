using UnityEngine;

[CreateAssetMenu(fileName = "Memory_New", menuName = "Horror-Memorized/Memory Data")]
public class MemoryData : ScriptableObject
{
    [Header("기억 제목 (예: 기록 1. 사건 발생 시각)")]
    [SerializeField] private string _memoryTitle = "사건 기록";

    [Header("주인공이 처음에 믿고 있는 거짓 기억")]
    [TextArea(3, 5)]
    [SerializeField] private string _falseStatement;

    [Header("모순을 깬 뒤 덮어씌워질 진짜 기억")]
    [TextArea(3, 5)]
    [SerializeField] private string _trueStatement;

    [Header("이 기억의 모순을 깨뜨리는 결정적 단서")]
    [SerializeField] private ClueData _contradictingClue;

    [Header("해결 시 수첩에 새로 추가될 다음 기억 (마지막 기억이면 비워둠)")] // [추가]
    [SerializeField] private MemoryData _nextMemory;

    public string MemoryTitle => _memoryTitle;
    public string FalseStatement => _falseStatement;
    public string TrueStatement => _trueStatement;
    public ClueData ContradictingClue => _contradictingClue;
    public MemoryData NextMemory => _nextMemory; // [추가]
}