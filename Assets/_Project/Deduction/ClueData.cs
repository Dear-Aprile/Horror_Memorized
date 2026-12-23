using UnityEngine;

[CreateAssetMenu(fileName = "Clue_New", menuName = "Horror-Memorized/Clue Data")]
public class ClueData : ScriptableObject
{
    [Header("단서 기본 정보")]
    [SerializeField] private string _clueName = "새 단서";
    [SerializeField] private Sprite _icon; // 추후 수첩 UI 아이콘용 (선택)

    [Header("수첩에 기록될 상세 설명")]
    [TextArea(3, 5)]
    [SerializeField] private string _description;

    [Header("최초 발견 시 주인공 독백 (추후 자막 연동)")]
    [TextArea(2, 3)]
    [SerializeField] private string _monologueText;

    public string ClueName => _clueName;
    public Sprite Icon => _icon;
    public string Description => _description;
    public string MonologueText => _monologueText;
}