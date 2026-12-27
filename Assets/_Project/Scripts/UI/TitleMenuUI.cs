using UnityEngine;
using UnityEngine.UI;

public class TitleMenuUI : MonoBehaviour
{
    [Header("패널 연결")]
    [SerializeField] private GameObject _titleMainBox;
    [SerializeField] private SettingsUI _settingsUI;

    [Header("타이틀 버튼")]
    [SerializeField] private Button _startButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _quitButton;

    [Header("시작할 본편 씬 이름")]
    [SerializeField] private string _gameSceneName = "Seogwang_Studio";

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        GameSettings.ApplyAudio();

        ShowTitleMain();
    }

    private void OnEnable()
    {
        if (_settingsUI != null) _settingsUI.OnBackClicked += ShowTitleMain;
        if (_startButton != null) _startButton.onClick.AddListener(OnClickStart);
        if (_settingsButton != null) _settingsButton.onClick.AddListener(OnClickSettings);
        if (_quitButton != null) _quitButton.onClick.AddListener(OnClickQuit);
    }

    private void OnDisable()
    {
        if (_settingsUI != null) _settingsUI.OnBackClicked -= ShowTitleMain;
        if (_startButton != null) _startButton.onClick.RemoveListener(OnClickStart);
        if (_settingsButton != null) _settingsButton.onClick.RemoveListener(OnClickSettings);
        if (_quitButton != null) _quitButton.onClick.RemoveListener(OnClickQuit);
    }

    private void ShowTitleMain()
    {
        if (_settingsUI != null) _settingsUI.gameObject.SetActive(false);
        if (_titleMainBox != null) _titleMainBox.SetActive(true);
    }

    private void OnClickStart()
    {
        GameSettings.Save();
        SceneFader.Instance.LoadScene(_gameSceneName);
    }

    private void OnClickSettings()
    {
        if (_titleMainBox != null) _titleMainBox.SetActive(false);
        if (_settingsUI != null) _settingsUI.gameObject.SetActive(true);
    }

    private void OnClickQuit()
    {
        GameSettings.Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}