using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class FlashlightFlicker : MonoBehaviour
{
    [Header("필수 연결 대상")]
    [SerializeField] private Light _flashlight;
    [SerializeField] private PlayerStateManager _stateManager;

    [Header("치직거림 설정")]
    [SerializeField] private float _duration = 1.6f;
    [SerializeField] private float _minInterval = 0.04f;
    [SerializeField] private float _maxInterval = 0.13f;

    [Header("선택: 손전등 치직거리는 효과음")]
    [SerializeField] private AudioClip _flickerSfx;

    private AudioSource _audioSource;
    private Coroutine _flickerCoroutine;
    private float _savedIntensity;
    private bool _isFlickering = false;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.playOnAwake = false;
    }

    private void OnDisable()
    {
        StopAndRestore();
    }

    // HorrorTriggerZone(UnityEvent)이나 Inspector 우클릭으로 실행
    [ContextMenu("손전등 치직거림 테스트")]
    public void TriggerFlicker()
    {
        if (_flashlight == null || !_flashlight.enabled) return;
        if (_stateManager != null && _stateManager.CurrentState != PlayerState.Explore) return;

        if (!_isFlickering)
            _savedIntensity = _flashlight.intensity;
        else if (_flickerCoroutine != null)
            StopCoroutine(_flickerCoroutine);

        _flickerCoroutine = StartCoroutine(FlickerRoutine());
    }

    private IEnumerator FlickerRoutine()
    {
        _isFlickering = true;

        if (_flickerSfx != null)
            _audioSource.PlayOneShot(_flickerSfx);

        float elapsed = 0f;
        while (elapsed < _duration)
        {
            // 도중에 단서를 줍거나 수첩을 열면 즉시 중단
            if (_stateManager != null && _stateManager.CurrentState != PlayerState.Explore)
                break;

            // 완전 꺼짐(0), 희미함(20%), 정상(100%) 사이를 불규칙하게 전환
            float roll = Random.value;
            if (roll < 0.45f) _flashlight.intensity = 0f;
            else if (roll < 0.75f) _flashlight.intensity = _savedIntensity * 0.2f;
            else _flashlight.intensity = _savedIntensity;

            float wait = Random.Range(_minInterval, _maxInterval);
            elapsed += wait;
            yield return new WaitForSeconds(wait);
        }

        StopAndRestore();
    }

    private void StopAndRestore()
    {
        if (!_isFlickering) return;

        _isFlickering = false;
        _flickerCoroutine = null;

        // Explore 상태일 때만 원래 밝기로 복원 (Inspect 감광 덮어쓰기 방지)
        if (_flashlight != null && (_stateManager == null || _stateManager.CurrentState == PlayerState.Explore))
            _flashlight.intensity = _savedIntensity;
    }
}