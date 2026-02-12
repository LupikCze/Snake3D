using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FoodController : MonoBehaviour
{
    public int growPerFood = 4;
    
    public AudioClip victorySound;
    public AudioClip eatSound;
    public Grid3D grid;
    public SnakeController snake;
    public GameObject foodPrefab;
    
    private GameObject _currentFood;
    private CubeCell _foodPosition;

    private void Start()
    {
        SpawnFood();
    }

    private void Update()
    {
        if (_currentFood == null) return;
        if (!snake.HeadCell.Equals(_foodPosition))return;
        
        SoundManager.Instance.PlaySound(eatSound);
        GameData.Instance.score += 1;
        snake.Grow(growPerFood);
        Destroy(_currentFood);
        SpawnFood();
    }
    
    private List<CubeCell> GetFreeCells()
    {
        var freeCells = new List<CubeCell>();
        foreach (CubeFace face in System.Enum.GetValues(typeof(CubeFace)))
        {
            for (var y = 0; y < grid.size; y++)
            {
                for (var x = 0; x < grid.size; x++)
                {
                    var cell = new CubeCell(face, new Vector2Int(x, y));
                    if (!snake.SegmentCells.Contains(cell))
                        freeCells.Add(cell);
                }
            }
        }

        return freeCells;
    }
    
    private async void PlayerWon()
    {
        GameData.Instance.playerWon = true;
        GameData.Instance.gameStarted = false;
        SoundManager.Instance.PlaySound(victorySound);
        await Task.Delay(2000);
        SceneManager.LoadScene("GameEndMenu");
    }

    private void SpawnFood()
    {
        var freeCells = GetFreeCells();
        
        if (freeCells.Count == 0)
        {
            PlayerWon();
            return;
        }
        
        _foodPosition = freeCells[Random.Range(0, freeCells.Count)];
        var worldPos = grid.ToWorld(_foodPosition);

        _currentFood = Instantiate(foodPrefab, worldPos, Quaternion.identity, transform);
        _currentFood.name = "Food";
    }
}