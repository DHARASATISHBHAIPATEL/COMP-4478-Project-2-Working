using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public GameObject MainMenuPanel;
    public GameObject SettingsPanel;
    public Slider VolumeSlider;
    public Toggle FullScreenToggle;

    void Start(){
        VolumeSlider.SetValueWithoutNotify(AudioListener.volume);
        FullScreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
    }
    public void PlayGame(){
        SceneManager.LoadScene("SampleScene");
    }
    public void OpenSettings(){
        MainMenuPanel.SetActive(false);
        SettingsPanel.SetActive(true);
    }
    public void CloseSettings(){
        MainMenuPanel.SetActive(true);
        SettingsPanel.SetActive(false);
    }
    public void SetVolume(float volume){
        AudioListener.volume = volume;
    }
    public void SetFullscreen(bool isFullscreen)
{
    Debug.Log("Fullscreen toggle called: " + isFullscreen);

    if (isFullscreen)
    {
        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        Screen.fullScreen = true;
    }
    else
    {
        Screen.fullScreenMode = FullScreenMode.Windowed;
        Screen.fullScreen = false;
    }

    Debug.Log("Current fullscreen mode: " + Screen.fullScreenMode);
}
}
