using UnityEngine;
using UnityEngine.Audio;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    [SerializeField] private AudioMixer mixer;

    private const string VolumeMusicKey = "MusicVolume";
    private const string MusicOnKey = "MusicOn";

     private const string VolumeAudioKey = "AudioVolume";
    private const string sMusicOnKey = "AudioOn";

    public float Volume { get; private set; }
    public bool MusicOn { get; private set; }

    private void Awake()
    {
       
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Volume = PlayerPrefs.GetFloat(VolumeMusicKey, 0.8f);
        MusicOn = PlayerPrefs.GetInt(MusicOnKey, 1) == 1;
        Apply();
    }

    public void SetVolume(float value)
    {
        Volume = value;
        PlayerPrefs.SetFloat(VolumeMusicKey, value);
        Apply();
    }

    public void SetMusicOn(bool on)
    {
        MusicOn = on;
        PlayerPrefs.SetInt(MusicOnKey, on ? 1 : 0);
        Apply();
    }

    private void Apply()
    {
        float db = MusicOn ? Mathf.Log10(Mathf.Max(Volume, 0.0001f)) * 20f : -80f;
        mixer.SetFloat(VolumeMusicKey, db);
        PlayerPrefs.Save();
    }
}
