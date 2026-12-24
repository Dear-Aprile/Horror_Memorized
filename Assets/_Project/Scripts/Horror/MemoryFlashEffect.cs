using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class MemoryFlashEffect : MonoBehaviour
{
    [Header("필수 연결 대상")]
    [SerializeField] private DeductionManager _deductionManager;
    [SerializeField] private Image _flashOverlay;        // 화면 전체를 덮는 흰색 이미지
    [SerializeField] private Transform _cameraTransform; // 흔들림을 줄 Main Camera

    [Header("플래시 연출 설정")]
    [SerializeField] private Color _flashColor = new Color(1f, 0.98f, 0.92f, 1f); // 미세하게 따뜻한 플래시 색
    [SerializeField] private float _flashHoldDuration = 0.08f; // 최대 밝기 유지 시간
    [SerializeField] private float _flashFadeDuration = 1.2f;  // 잔상이 서서히 꺼지는 시간

    [Header("카메라 흔들림 설정")]
    [SerializeField] private float _shakeDuration = 0.45f;
    [SerializeField] private float _shakeIntensity = 0.07f;

    [Header("효과음 (추후 에셋 추가 시 드래그해서 연결)")]
    [SerializeField] private AudioClip _flashSfx;  // 카메라 셔터 / 기억 충격음
    [SerializeField] private AudioClip _unlockSfx; // 멀리서 철컥 열리는 문 소리
    [SerializeField] private float _unlockSfxDelay = 0.4f;

    private AudioSource _audioSource;
    private Vector3 _originalCameraLocalPos;
    private Coroutine _flashCoroutine;
    private Coroutine _shakeCoroutine;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.playOnAwake = false;

        if (_cameraTransform != null)
            _originalCameraLocalPos = _cameraTransform.localPosition;

        SetFlashAlpha(0f);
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
        TriggerMemoryShock();
    }

    // Inspector 우클릭 메뉴에서 Play 중 바로 연출을 테스트해 볼 수 있는 기능
    [ContextMenu("플래시 & 흔들림 연출 테스트")]
    public void TriggerMemoryShock()
    {
        if (_flashCoroutine != null) StopCoroutine(_flashCoroutine);
        _flashCoroutine = StartCoroutine(FlashRoutine());

        if (_cameraTransform != null)
        {
            if (_shakeCoroutine != null) StopCoroutine(_shakeCoroutine);
            _shakeCoroutine = StartCoroutine(ShakeRoutine());
        }

        PlayShockSounds();
    }

    private IEnumerator FlashRoutine()
    {
        // 순간적으로 강하게 터짐
        SetFlashAlpha(0.95f);
        yield return new WaitForSeconds(_flashHoldDuration);

        // 처음엔 빠르게, 끝부분은 잔상처럼 천천히 사라지게 제곱 곡선(Ease-Out) 적용
        float elapsed = 0f;
        while (elapsed < _flashFadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / _flashFadeDuration;
            float alpha = Mathf.Pow(1f - t, 2f) * 0.95f;
            SetFlashAlpha(alpha);
            yield return null;
        }

        SetFlashAlpha(0f);
        _flashCoroutine = null;
    }

    private IEnumerator ShakeRoutine()
    {
        float elapsed = 0f;
        while (elapsed < _shakeDuration)
        {
            elapsed += Time.deltaTime;
            // 시간이 지날수록 흔들림이 약해지도록 감쇠 적용
            float damper = 1f - (elapsed / _shakeDuration);
            Vector3 randomOffset = Random.insideUnitSphere * (_shakeIntensity * damper);
            _cameraTransform.localPosition = _originalCameraLocalPos + randomOffset;
            yield return null;
        }

        // FirstPersonController의 회전은 건드리지 않고 위치만 원래 눈높이(0, 1.65, 0)로 복구
        _cameraTransform.localPosition = _originalCameraLocalPos;
        _shakeCoroutine = null;
    }

    private void PlayShockSounds()
    {
        if (_flashSfx != null)
            _audioSource.PlayOneShot(_flashSfx);

        if (_unlockSfx != null)
            StartCoroutine(PlayDelayedSfx(_unlockSfx, _unlockSfxDelay));
    }

    private IEnumerator PlayDelayedSfx(AudioClip clip, float delay)
    {
        yield return new WaitForSeconds(delay);
        _audioSource.PlayOneShot(clip);
    }

    private void SetFlashAlpha(float alpha)
    {
        if (_flashOverlay == null) return;
        Color c = _flashColor;
        c.a = alpha;
        _flashOverlay.color = c;
    }
}