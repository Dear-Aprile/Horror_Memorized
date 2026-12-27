using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuUI : MonoBehaviour
{
    [Header("시스템 연결")]
    [SerializeField] private PlayerStateManager _stateManager;
    [SerializeField] private PlayerInputHandler _input;

    [Header("패널 연결")]
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private GameObject _pauseMainBox;
    [SerializeField] private SettingsUI _settingsUI;

    [Header("메인 일시정지 버튼")]
    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _titleButton;
    [SerializeField] private Button _quitButton;

    [Header("타이틀 씬 이름 (M4-P3에서 생성)")]
    [SerializeField] private string _titleSceneName = "Title";

    private void Awake()
    {
        GameSettings.ApplyAudio();

        if (_pausePanel != null) _pausePanel.SetActive(false);
        if (_settingsUI != null) _settingsUI.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (_input != null) _input.OnPauseTogglePressed += TogglePause;
        if (_settingsUI != null) _settingsUI.OnBackClicked += ShowPauseMain;

        if (_resumeButton != null) _resumeButton.onClick.AddListener(ResumeGame);
        if (_settingsButton != null) _settingsButton.onClick.AddListener(OpenSettings);
        if (_titleButton != null) _titleButton.onClick.AddListener(ReturnToTitle);
        if (_quitButton != null) _quitButton.onClick.AddListener(QuitGame);
    }

    private void OnDisable()
    {
        if (_input != null) _input.OnPauseTogglePressed -= TogglePause;
        if (_settingsUI != null) _settingsUI.OnBackClicked -= ShowPauseMain;

        if (_resumeButton != null) _resumeButton.onClick.RemoveListener(ResumeGame);
        if (_settingsButton != null) _settingsButton.onClick.RemoveListener(OpenSettings);
        if (_titleButton != null) _titleButton.onClick.RemoveListener(ReturnToTitle);
        if (_quitButton != null) _quitButton.onClick.RemoveListener(QuitGame);
    }

    private void OnDestroy()
    {
        // 씬 전환 시 Time.timeScale이 0으로 굳는 버그 방지
        Time.timeScale = 1f;
    }

    private void TogglePause()
    {
        if (_stateManager.CurrentState == PlayerState.Explore)
            PauseGame();
        else if (_stateManager.CurrentState == PlayerState.Paused)
            ResumeGame();
    }

    private void PauseGame()
    {
        Time.timeScale = 0f;
        _stateManager.SetState(PlayerState.Paused);

        _pausePanel.SetActive(true);
        ShowPauseMain();
    }

    public void ResumeGame()
    {
        GameSettings.Save();
        Time.timeScale = 1f;

        if (_settingsUI != null) _settingsUI.gameObject.SetActive(false);
        _pausePanel.SetActive(false);
        _stateManager.SetState(PlayerState.Explore);
    }

    private void ShowPauseMain()
    {
        if (_settingsUI != null) _settingsUI.gameObject.SetActive(false);
        if (_pauseMainBox != null) _pauseMainBox.SetActive(true);
    }

    private void OpenSettings()
    {
        if (_pauseMainBox != null) _pauseMainBox.SetActive(false);
        if (_settingsUI != null) _settingsUI.gameObject.SetActive(true);
    }

    private void ReturnToTitle()
    {
        GameSettings.Save();
        SceneFader.Instance.LoadScene(_titleSceneName);
    }

    private void QuitGame()
    {
        GameSettings.Save();
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}