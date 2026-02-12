using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public TextMeshProUGUI soundText;
    
    public void StartGame()
    {
        SceneManager.LoadScene("Game");
        GameData.Instance.gameStarted = true;
    }

    public void QuitApp()
    {
        Application.Quit();
    }

    public void ChangeSoundSettings()
    {
        GameData.Instance.ChangeSoundSettings();
        soundText.text = "Sound: " + (GameData.Instance.isSoundOn ? "On" : "Off");
    }
}
