using UnityEngine;

public static class GameSettings
{
    private const string KeySensitivity = "Settings_MouseSensitivity";
    private const string KeyVolume = "Settings_MasterVolume";
    private const string KeyBrightness = "Settings_Brightness";

    public const float DefaultSensitivity = 0.15f;
    public const float DefaultVolume = 0.8f;
    public const float DefaultBrightness = -0.15f;

    public static float MouseSensitivity
    {
        get => PlayerPrefs.GetFloat(KeySensitivity, DefaultSensitivity);
        set => PlayerPrefs.SetFloat(KeySensitivity, Mathf.Clamp(value, 0.05f, 0.5f));
    }

    public static float MasterVolume
    {
        get => PlayerPrefs.GetFloat(KeyVolume, DefaultVolume);
        set => PlayerPrefs.SetFloat(KeyVolume, Mathf.Clamp01(value));
    }

    public static float Brightness
    {
        get => PlayerPrefs.GetFloat(KeyBrightness, DefaultBrightness);
        set => PlayerPrefs.SetFloat(KeyBrightness, Mathf.Clamp(value, -1.0f, 1.0f));
    }

    public static void ApplyAudio()
    {
        AudioListener.volume = MasterVolume;
    }

    public static void Save()
    {
        PlayerPrefs.Save();
    }
}