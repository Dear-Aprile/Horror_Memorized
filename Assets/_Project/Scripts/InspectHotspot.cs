using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class InspectHotspot : MonoBehaviour
{
    [Header("이 흔적을 발견했을 때 수첩에 등록될 단서")]
    [SerializeField] private ClueData _clueData;

    [Header("시선을 맞췄을 때 띄울 안내 문구")]
    [SerializeField] private string _hotspotPrompt = "[좌클릭] 숨겨진 흔적 확인";

    // 발견 시 DeductionManager가 구독해 단서를 수집
    public static event Action<ClueData> OnHotspotDiscovered;

    private Collider _collider;
    private bool _isDiscovered = false;

    public bool IsDiscovered => _isDiscovered;
    public string HotspotPrompt => _isDiscovered ? "[확인 완료]" : _hotspotPrompt;

    private void Awake()
    {
        _collider = GetComponent<Collider>();
        _collider.isTrigger = true;
        // 평소 탐색(Explore) 중에는 꺼두고, 확대 관찰(Inspect) 때만 켭니다.
        _collider.enabled = false;
    }

    public void SetDetectable(bool active)
    {
        if (_collider != null)
            _collider.enabled = active;
    }

    public void Discover()
    {
        if (_isDiscovered) return;
        _isDiscovered = true;

        if (_clueData != null)
            OnHotspotDiscovered?.Invoke(_clueData);
    }
}