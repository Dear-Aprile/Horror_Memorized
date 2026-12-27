using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [Header("슬라이더 연결")]
    [SerializeField] private Slider _sensitivitySlider;
    [SerializeField] private Slider _volumeSlider;
    [SerializeField] private Slider _brightnessSlider;

    [Header("수치 표시 텍스트")]
    [SerializeField] private TMP_Text _sensitivityValueText;
    [SerializeField] private TMP_Text _volumeValueText;
    [SerializeField] private TMP_Text _brightnessValueText;

    [Header("뒤로가기 버튼")]
    [SerializeField] private Button _backButton;

    public event Action OnBackClicked;

    private FirstPersonController _fpsController;
    private HorrorPostProcess _postProcess;

    private void Awake()
    {
        _fpsController = FindFirstObjectByType<FirstPersonController>();
        _postProcess = FindFirstObjectByType<HorrorPostProcess>();

        // 슬라이더 최소/최대 범위를 코드에서 자동 고정
        if (_sensitivitySlider != null)
        {
            _sensitivitySlider.minValue = 0.05f;
            _sensitivitySlider.maxValue = 0.50f;
            _sensitivitySlider.onValueChanged.AddListener(HandleSensitivityChanged);
        }

        if (_volumeSlider != null)
        {
            _volumeSlider.minValue = 0f;
            _volumeSlider.maxValue = 1f;
            _volumeSlider.onValueChanged.AddListener(HandleVolumeChanged);
        }

        if (_brightnessSlider != null)
        {
            _brightnessSlider.minValue = -1.0f;
            _brightnessSlider.maxValue = 1.0f;
            _brightnessSlider.onValueChanged.AddListener(HandleBrightnessChanged);
        }

        if (_backButton != null)
            _backButton.onClick.AddListener(HandleBackClicked);
    }

    private void OnEnable()
    {
        RefreshSliders();
    }

    private void RefreshSliders()
    {
        float sens = GameSettings.MouseSensitivity;
        float vol = GameSettings.MasterVolume;
        float bright = GameSettings.Brightness;

        if (_sensitivitySlider != null) _sensitivitySlider.SetValueWithoutNotify(sens);
        if (_volumeSlider != null) _volumeSlider.SetValueWithoutNotify(vol);
        if (_brightnessSlider != null) _brightnessSlider.SetValueWithoutNotify(bright);

        UpdateLabels(sens, vol, bright);
    }

    private void HandleSensitivityChanged(float value)
    {
        GameSettings.MouseSensitivity = value;
        if (_fpsController != null) _fpsController.SetMouseSensitivity(value);
        if (_sensitivityValueText != null) _sensitivityValueText.text = value.ToString("0.00");
    }

    private void HandleVolumeChanged(float value)
    {
        GameSettings.MasterVolume = value;
        GameSettings.ApplyAudio();
        if (_volumeValueText != null) _volumeValueText.text = $"{Mathf.RoundToInt(value * 100f)}%";
    }

    private void HandleBrightnessChanged(float value)
    {
        GameSettings.Brightness = value;
        if (_postProcess != null) _postProcess.SetBrightness(value);
        if (_brightnessValueText != null) _brightnessValueText.text = value.ToString("+0.00;-0.00;0.00");
    }

    private void UpdateLabels(float sens, float vol, float bright)
    {
        if (_sensitivityValueText != null) _sensitivityValueText.text = sens.ToString("0.00");
        if (_volumeValueText != null) _volumeValueText.text = $"{Mathf.RoundToInt(vol * 100f)}%";
        if (_brightnessValueText != null) _brightnessValueText.text = bright.ToString("+0.00;-0.00;0.00");
    }

    private void HandleBackClicked()
    {
        GameSettings.Save();
        gameObject.SetActive(false);
        OnBackClicked?.Invoke();
    }
}