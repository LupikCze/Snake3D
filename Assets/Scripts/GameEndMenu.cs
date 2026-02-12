using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndMenu : MonoBehaviour
{
    public TextMeshProUGUI gameResultText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highestScoreText;

    private void Start()
    {
        scoreText.text = "Score: " + GameData.Instance.score;
        CheckHighScore();
        highestScoreText.text = "Highest Score: " + GetHighestScore();
        gameResultText.text = GameData.Instance.playerWon ? "You Won!" : "Game Over";
    }
    
    private int GetHighestScore()
    {
        return PlayerPrefs.GetInt("HighestScore", 0);
    }
    
    private void CheckHighScore()
    {
        var highestScore = GetHighestScore();
        if (GameData.Instance.score > highestScore)
        {
            PlayerPrefs.SetInt("HighestScore", GameData.Instance.score);
        }
    }
    
    private void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void GoToMainMenu()
    {
        GameData.Instance.ResetGameData();
        GoToScene("MainMenu");
    }

    public void RestartGame()
    {
        GameData.Instance.ResetGameData();
        GoToScene("Game");
        GameData.Instance.gameStarted = true;
    }
}
