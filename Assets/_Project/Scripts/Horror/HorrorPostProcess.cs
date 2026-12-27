using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class HorrorPostProcess : MonoBehaviour
{
    [Header("필수 연결 대상")]
    [SerializeField] private Volume _globalVolume;
    [SerializeField] private DeductionManager _deductionManager;

    [Header("공포/기억 충격 시 화면 왜곡 수치")]
    [SerializeField] private float _pulseDuration = 1.4f;
    [SerializeField] private float _peakChromatic = 0.85f;      // 색수차 최대치 (0~1)
    [SerializeField] private float _peakLensDistortion = -0.35f; // 화면 어지럼증 왜곡 (-1~1)
    [SerializeField] private float _peakVignette = 0.58f;        // 시야 좁아짐 최대치

    private ChromaticAberration _chromatic;
    private LensDistortion _lensDistortion;
    private Vignette _vignette;
    private ColorAdjustments _colorAdjustments;

    private float _baseChromatic;
    private float _baseLensDistortion;
    private float _baseVignette;

    private Coroutine _pulseCoroutine;

    private void Awake()
    {
        if (_globalVolume == null || _globalVolume.profile == null) return;

        // .profile 접근 시 런타임 복제본이 자동 생성되어 에디터 원본 에셋을 오염시키지 않음
        if (_globalVolume.profile.TryGet(out _chromatic))
        {
            _chromatic.intensity.overrideState = true;
            _baseChromatic = _chromatic.intensity.value;
        }

        if (_globalVolume.profile.TryGet(out _lensDistortion))
        {
            _lensDistortion.intensity.overrideState = true;
            _baseLensDistortion = _lensDistortion.intensity.value;
        }

        if (_globalVolume.profile.TryGet(out _vignette))
        {
            _vignette.intensity.overrideState = true;
            _baseVignette = _vignette.intensity.value;
        }

        if (_globalVolume.profile.TryGet(out _colorAdjustments))
        {
            _colorAdjustments.postExposure.overrideState = true;
            _colorAdjustments.postExposure.value = GameSettings.Brightness;
        }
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
        TriggerDistortionPulse();
    }

    // HorrorTriggerZone(UnityEvent) 또는 Inspector 우클릭으로 즉시 발동 가능
    [ContextMenu("화면 왜곡 펄스 테스트")]
    public void TriggerDistortionPulse()
    {
        if (_pulseCoroutine != null)
            StopCoroutine(_pulseCoroutine);

        _pulseCoroutine = StartCoroutine(PulseRoutine());
    }

    // [M4-P2] 설정창의 '화면 밝기' 슬라이더에서 호출할 함수 (-1.5 ~ +1.5 권장)
    public void SetBrightness(float postExposure)
    {
        if (_colorAdjustments != null)
            _colorAdjustments.postExposure.value = postExposure;
    }

    private IEnumerator PulseRoutine()
    {
        // 1. 짧게 강하게 치고 올라감 (0.12초)
        float riseTime = 0.12f;
        float elapsed = 0f;
        while (elapsed < riseTime)
        {
            elapsed += Time.deltaTime;
            ApplyDistortionLerp(elapsed / riseTime);
            yield return null;
        }
        ApplyDistortionLerp(1f);

        // 2. 잔상처럼 서서히 원래 화면으로 복구 (Ease-Out 제곱 곡선)
        elapsed = 0f;
        while (elapsed < _pulseDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / _pulseDuration;
            float strength = Mathf.Pow(1f - t, 2f);
            ApplyDistortionLerp(strength);
            yield return null;
        }

        ApplyDistortionLerp(0f);
        _pulseCoroutine = null;
    }

    private void ApplyDistortionLerp(float t)
    {
        if (_chromatic != null)
            _chromatic.intensity.value = Mathf.Lerp(_baseChromatic, _peakChromatic, t);

        if (_lensDistortion != null)
            _lensDistortion.intensity.value = Mathf.Lerp(_baseLensDistortion, _peakLensDistortion, t);

        if (_vignette != null)
            _vignette.intensity.value = Mathf.Lerp(_baseVignette, _peakVignette, t);
    }
}