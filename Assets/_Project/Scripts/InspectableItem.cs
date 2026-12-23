using System;
using UnityEngine;

public class InspectableItem : MonoBehaviour, IInteractable
{
    [Header("연결할 단서 데이터 (일반 소품이면 비워둠)")]
    [SerializeField] private ClueData _clueData;

    [Header("단서 데이터가 없을 때 사용할 이름")]
    [SerializeField] private string _fallbackName = "수상한 물건";

    public static event Action<InspectableItem> OnInspectRequested;

    public ClueData ClueData => _clueData;
    public string ItemName => _clueData != null ? _clueData.ClueName : _fallbackName;
    public string InteractionPrompt => $"[E] {ItemName} 조사하기";

    public void Interact()
    {
        OnInspectRequested?.Invoke(this);
    }
}