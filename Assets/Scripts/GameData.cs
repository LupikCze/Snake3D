using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;
    
    public bool gameStarted = false;
    public bool isSoundOn = true;
    public bool playerWon = false;
    public int score = 0;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void ResetGameData()
    {
        gameStarted = false;
        playerWon = false;
        score = 0;
    }
    
    public void ChangeSoundSettings()
    {
        isSoundOn = !isSoundOn;
    }
}
