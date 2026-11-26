using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuManager : MonoBehaviour{
    [Header("Panels")]
    public GameObject PausePanel;
    public GameObject SettingsPanel;
    [Header("Settings Controls")]
    public Slider VolumeSlider;
    public Toggle FullScreenToggle;
    private bool isPaused = false;

    void Start(){
        PausePanel.SetActive(false);
        SettingsPanel.SetActive(false);

        Time.timeScale = 1f;

        LoadSettingsValues();
    }
    void Update(){
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame){
            if (SettingsPanel.activeSelf){
                CloseSettings();
            }
            else if (isPaused){
                ResumeGame();
            }
            else{
                PauseGame();
            }
        }
    }
    public void PauseGame(){
        PausePanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }
    public void ResumeGame(){
        SettingsPanel.SetActive(false);
        PausePanel.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;
    }
    public void OpenSettings(){
        LoadSettingsValues();

        PausePanel.SetActive(false);
        SettingsPanel.SetActive(true);
    }
    public void CloseSettings(){
        SettingsPanel.SetActive(false);
        PausePanel.SetActive(true);
    }
    public void SetVolume(float volume){
        AudioListener.volume = volume;
    }
    public void SetFullscreen(bool isFullscreen){
        if (isFullscreen){
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
            Screen.fullScreen = true;
        }
        else{
            Screen.fullScreenMode = FullScreenMode.Windowed;
            Screen.fullScreen = false;
        }
    }
    private void LoadSettingsValues(){
        VolumeSlider.SetValueWithoutNotify(AudioListener.volume);
        FullScreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
    }
    public void ReturnToMainMenu(){
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }
}
