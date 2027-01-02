using UnityEngine;
using UnityEngine.Audio;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    [SerializeField] private AudioMixer mixer;

    private const string VolumeMusicKey = "MusicVolume";
    private const string MusicOnKey = "MusicOn";

    private const string VolumeAudioKey = "AudioVolume";
    private const string AudioOnKey = "AudioOn";

    public float MusicVolume { get; private set; }
    public bool MusicOn { get; private set; }

    public float AudioVolume { get; private set; }
    public bool AudioOn { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        MusicVolume = Mathf.Clamp01(
            PlayerPrefs.GetFloat(VolumeMusicKey, 0.8f)
        );
        MusicOn = PlayerPrefs.GetInt(MusicOnKey, 1) == 1;

        AudioVolume = Mathf.Clamp01(
            PlayerPrefs.GetFloat(VolumeAudioKey, 0.8f)
        );
        AudioOn = PlayerPrefs.GetInt(AudioOnKey, 1) == 1;
    }

    private void Start()
    {
        Apply();
    }

    public void SetMusicVolume(float value)
    {
        MusicVolume = Mathf.Clamp01(value);

        PlayerPrefs.SetFloat(VolumeMusicKey, MusicVolume);

        Apply();
        PlayerPrefs.Save();
    }

    public void SetMusicOn(bool on)
    {
        MusicOn = on;

        PlayerPrefs.SetInt(MusicOnKey, on ? 1 : 0);

        Apply();
        PlayerPrefs.Save();
    }

    public void SetAudioVolume(float value)
    {
        AudioVolume = Mathf.Clamp01(value);

        PlayerPrefs.SetFloat(VolumeAudioKey, AudioVolume);

        Apply();
        PlayerPrefs.Save();
    }

    public void SetAudioOn(bool on)
    {
        AudioOn = on;

        PlayerPrefs.SetInt(AudioOnKey, on ? 1 : 0);

        Apply();
        PlayerPrefs.Save();
    }

    private void Apply()
    {
        if (mixer == null)
        {
            Debug.LogWarning("AudioMixer не назначен.", this);
            return;
        }

        float musicVolume = ToDecibels(MusicVolume, MusicOn);
        float audioVolume = ToDecibels(AudioVolume, AudioOn);

        mixer.SetFloat(VolumeMusicKey, musicVolume);
        mixer.SetFloat(VolumeAudioKey, audioVolume);
    }

    private static float ToDecibels(float volume, bool isOn)
    {
        return isOn
            ? Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f
            : -80f;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}