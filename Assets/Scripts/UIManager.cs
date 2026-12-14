using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject _start;
    [SerializeField] private GameObject _settings;
    [SerializeField] private GameObject _help;

    public void NavigateStart()
    {
        _start.SetActive(true);
        _settings.SetActive(false);
        _help.SetActive(false);
        SceneManager.LoadScene(1);
    }

    public void NavigateSettings()
    {
        _start.SetActive(false);
        _settings.SetActive(true);
        _help.SetActive(false);
        SceneManager.LoadScene(2);
    }

    public void NavigateHelp()
    {
        _start.SetActive(false);
        _settings.SetActive(false);
        _help.SetActive(true);
        SceneManager.LoadScene(3);
    }

}

