using UnityEngine;
using UnityEngine.SceneManagement; 
using UnityEngine.UI;
using UnityEngine.Audio; // We need this to talk to the Audio Mixer!

public class StartMenuManager : MonoBehaviour
{
    public GameObject settingsPanel; 
    public AudioMixer mainMixer; // A slot for your Audio Mixer

    public void StartGame()
    {
        SceneManager.LoadScene("GameScene-ALU"); 
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true); 
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false); 
    }

    // --- NEW SETTINGS FUNCTIONS ---

    // This gets called by the Checkbox (Toggle)
    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        Debug.Log("Fullscreen is now: " + isFullscreen); // Just to prove it works in the editor!
    }

    // This gets called by the Slider
    public void SetVolume(float volume)
    {
        // We convert the linear slider (0 to 1) into audio Decibels (-80 to 0)
        mainMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);
    }
}