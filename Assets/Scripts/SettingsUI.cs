using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Toggle musicToggle;

    [SerializeField] private Slider audioSlider;
    [SerializeField] private Toggle audioToggle;

    private SettingsManager settings;

    private void Start()
    {
        settings = SettingsManager.Instance;

        if (settings == null)
        {
            Debug.LogError(
                "SettingsManager отсутствует. Запусти игру со сцены с менеджером.",
                this
            );

            return;
        }

        musicSlider.SetValueWithoutNotify(settings.MusicVolume);
        musicToggle.SetIsOnWithoutNotify(settings.MusicOn);

        audioSlider.SetValueWithoutNotify(settings.AudioVolume);
        audioToggle.SetIsOnWithoutNotify(settings.AudioOn);

        musicSlider.onValueChanged.AddListener(settings.SetMusicVolume);
        musicToggle.onValueChanged.AddListener(settings.SetMusicOn);

        audioSlider.onValueChanged.AddListener(settings.SetAudioVolume);
        audioToggle.onValueChanged.AddListener(settings.SetAudioOn);
    }

    private void OnDestroy()
    {
        if (settings == null)
        {
            return;
        }

        musicSlider.onValueChanged.RemoveListener(settings.SetMusicVolume);
        musicToggle.onValueChanged.RemoveListener(settings.SetMusicOn);

        audioSlider.onValueChanged.RemoveListener(settings.SetAudioVolume);
        audioToggle.onValueChanged.RemoveListener(settings.SetAudioOn);
    }

    public void Navigate()
    {
        SceneManager.LoadScene(0);
    }
}