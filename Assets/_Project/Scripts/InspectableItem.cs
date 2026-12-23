using System;
using UnityEngine;

public class InspectableItem : MonoBehaviour, IInteractable
{
    [Header("단서 기본 정보")]
    [SerializeField] private string _itemName = "수상한 사진";

    // 어떤 물건이든 조사(E)를 누르면 ObjectInspector에게 신호를 보냄 (옵저버 패턴)
    public static event Action<InspectableItem> OnInspectRequested;

    public string ItemName => _itemName;
    public string InteractionPrompt => $"[E] {_itemName} 조사하기";

    public void Interact()
    {
        OnInspectRequested?.Invoke(this);
    }
}