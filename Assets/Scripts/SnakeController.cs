using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SnakeController : MonoBehaviour, Controls.ISnakeActions
{
    public CubeFace startFace = CubeFace.Front;  
    public Vector2Int startPosition = new (3, 3);  
    public float moveInterval = 0.3f;
    
    public AudioClip moveSound;
    public AudioClip changeMoveSound;
    public AudioClip loseSound;
    public Grid3D grid;
    public GameObject segmentPrefab;
    public CubeRotator cubeRotator;
    
    [HideInInspector] public CubeCell HeadCell;  
    [HideInInspector] public List<CubeCell> SegmentCells = new ();  
    [HideInInspector] public ControlsInvert ControlsInvert = new ();
    
    private List<GameObject> _segments = new ();  
    private int _segmentsToGrow = 0;  
    private Controls _controls;  
    private Vector2 _moveInput;  
    private Vector2Int _direction = Vector2Int.up;  
    private float _moveTimer;  

    private void Awake()  
    {  
        InitializeControls();
    }
    private void Start()  
    {  
        InitializeSnake();
    }  
    private void Update()  
    {  
        if(GameData.Instance == null || !GameData.Instance.gameStarted) return;
        
        _moveTimer += Time.deltaTime;  
        if (_moveTimer < moveInterval)return;
        MoveSnake();
        _moveTimer = 0f;  
        
        SoundManager.Instance.PlaySound(moveSound);
    }

    private void InitializeSnake()
    {
        HeadCell = new CubeCell(startFace, startPosition);  
        SegmentCells.Add(HeadCell);  
        var headObj = Instantiate(segmentPrefab, grid.ToWorld(HeadCell), Quaternion.identity, transform);  
        _segments.Add(headObj);  
    }
    private void InitializeControls()
    {
        _controls = new Controls();  
        _controls.Snake.SetCallbacks(this);  
    }
    private void OnEnable() => _controls.Snake.Enable();  
    private void OnDisable() => _controls.Snake.Disable();

    private void ApplyControlsInversion(ref Vector2 moveInput)
    {
        if (ControlsInvert.Swap)
        {
            (moveInput.x, moveInput.y) = (moveInput.y, moveInput.x);
        }
        
        if (ControlsInvert.InvertX)
        {
            moveInput.x *= -1;
        }

        if (ControlsInvert.InvertY)
        {
            moveInput.y *= -1;
        }
    }
    
    private Vector2Int GetNewDirection(Vector2 moveInput)
    {
        return moveInput.y > 0 ? Vector2Int.up :
            moveInput.y < 0 ? Vector2Int.down :
            moveInput.x > 0 ? Vector2Int.left :
            moveInput.x < 0 ? Vector2Int.right :
            _direction;
    }

    private bool IsOppositeDirection(Vector2Int newDirection, Vector2Int oldDirection)
    {
        return newDirection + oldDirection == Vector2Int.zero;
    }
    
    
    private void MoveSnake()  
    {  
        var newHead = GetNextCell(HeadCell, _direction);
        
        for (var i = 1; i < SegmentCells.Count; i++)  
        {  
            var seg = SegmentCells[i];
            if (seg.Face == newHead.Face && seg.Position == newHead.Position)  
            {
                GameOver();  
                return;
            }  
        }

        SegmentCells.Insert(0, newHead);  
        HeadCell = newHead;  
        
        if (_segmentsToGrow == 0)
        {
            SegmentCells.RemoveAt(SegmentCells.Count - 1);
        }
        else
        {
            _segmentsToGrow--;
            var tailPos = SegmentCells[SegmentCells.Count - 1];
            var newSegObj = Instantiate(segmentPrefab, grid.ToWorld(tailPos), Quaternion.identity, transform);
            _segments.Add(newSegObj);
        }

        for (var i = 0; i < _segments.Count; i++)
        {
            _segments[i].transform.position = grid.ToWorld(SegmentCells[i]);
        }
    }  
    
    
    private CubeCell GetNextCell(CubeCell current, Vector2Int dir)  
    {
        var nextPos = current.Position + dir;  
        var nextFace = current.Face;

        if (nextPos.x > grid.size - 1)
        {
            switch (current.Face)
            {
                case CubeFace.Front:
                    EdgeOverlap(CubeFace.Left,CubeFace.Front,0,current.Position.y);
                    break;
                case CubeFace.Right:
                    EdgeOverlap(CubeFace.Front,CubeFace.Right,0,current.Position.y);
                    break;
                case CubeFace.Top:
                    EdgeOverlap(CubeFace.Left,CubeFace.Top,current.Position.y,grid.size - 1,direction:Vector2Int.down);
                    break;
                case CubeFace.Bottom:
                    EdgeOverlap(CubeFace.Left,CubeFace.Bottom,grid.size - 1 - current.Position.y,0,direction:Vector2Int.up);
                    break;
                case CubeFace.Back:
                    EdgeOverlap(CubeFace.Right, CubeFace.Back, 0, current.Position.y);
                    break;
                case CubeFace.Left:
                    EdgeOverlap(CubeFace.Back, CubeFace.Left, 0, current.Position.y);
                    break;
                default:
                    Debug.LogError($"{current.Face} is not a valid cube face");
                    break;
            }
        }  
        else if (nextPos.x < 0)
        {
            switch (current.Face)
            {
                case CubeFace.Front:
                    EdgeOverlap(CubeFace.Right, CubeFace.Front, grid.size - 1, current.Position.y);
                    break;

                case CubeFace.Right:
                    EdgeOverlap(CubeFace.Back, CubeFace.Right, grid.size - 1, current.Position.y);
                    break;

                case CubeFace.Top:
                    EdgeOverlap(
                        CubeFace.Right,
                        CubeFace.Top,
                        grid.size - 1 - current.Position.y,
                        grid.size - 1,
                        direction: Vector2Int.down
                    );
                    break;

                case CubeFace.Bottom:
                    EdgeOverlap(
                        CubeFace.Right,
                        CubeFace.Bottom,
                        current.Position.y,
                        0,
                        direction: Vector2Int.up
                    );
                    break;

                case CubeFace.Back:
                    EdgeOverlap(CubeFace.Left, CubeFace.Back, grid.size - 1, current.Position.y);
                    break;

                case CubeFace.Left:
                    EdgeOverlap(CubeFace.Front, CubeFace.Left, grid.size - 1, current.Position.y);
                    break;
                default:
                    Debug.LogError($"{current.Face} is not a valid cube face");
                    break;
            }
        }
        else if (nextPos.y < 0)
        {
            switch (current.Face)
            {
                case CubeFace.Front:
                    EdgeOverlap(CubeFace.Bottom, CubeFace.Front, current.Position.x, grid.size - 1);
                    break;

                case CubeFace.Right:
                    EdgeOverlap(
                        CubeFace.Bottom,
                        CubeFace.Right,
                        0,
                        current.Position.x,
                        direction: Vector2Int.right
                    );
                    break;

                case CubeFace.Top:
                    EdgeOverlap(CubeFace.Front, CubeFace.Top, current.Position.x, grid.size - 1);
                    break;

                case CubeFace.Bottom:
                    EdgeOverlap(
                        CubeFace.Back,
                        CubeFace.Bottom,
                        grid.size - 1 - current.Position.x,
                        0,
                        direction: Vector2Int.up
                    );
                    break;

                case CubeFace.Back:
                    EdgeOverlap(
                        CubeFace.Bottom,
                        CubeFace.Back,
                        grid.size - 1 - current.Position.x,
                        0,
                        direction: Vector2Int.up
                    );
                    break;

                case CubeFace.Left:
                    EdgeOverlap(
                        CubeFace.Bottom,
                        CubeFace.Left,
                        grid.size - 1,
                        grid.size - 1 - current.Position.x,
                        direction: Vector2Int.left
                    );
                    break;
                default:
                    Debug.LogError($"{current.Face} is not a valid cube face");
                    break;
            }
        }
        else if (nextPos.y > grid.size - 1)
        {
            switch (current.Face)
            {
                case CubeFace.Front:
                    EdgeOverlap(CubeFace.Top, CubeFace.Front, current.Position.x, 0);
                    break;

                case CubeFace.Right:
                    EdgeOverlap(
                        CubeFace.Top,
                        CubeFace.Right,
                        0,
                        grid.size - 1 - current.Position.x,
                        direction: Vector2Int.right
                    );
                    break;

                case CubeFace.Top:
                    EdgeOverlap(
                        CubeFace.Back,
                        CubeFace.Top,
                        grid.size - 1 - current.Position.x,
                        grid.size - 1,
                        direction: Vector2Int.down
                    );
                    break;

                case CubeFace.Bottom:
                    EdgeOverlap(CubeFace.Front, CubeFace.Bottom, current.Position.x, 0);
                    break;

                case CubeFace.Back:
                    EdgeOverlap(
                        CubeFace.Top,
                        CubeFace.Back,
                        grid.size - 1 - current.Position.x,
                        grid.size - 1,
                        direction: Vector2Int.down
                    );
                    break;

                case CubeFace.Left:
                    EdgeOverlap(
                        CubeFace.Top,
                        CubeFace.Left,
                        grid.size - 1,
                        current.Position.x,
                        direction: Vector2Int.left
                    );
                    break;
                default:
                    Debug.LogError($"{current.Face} is not a valid cube face");
                    break;
            }
        }
  

        return new CubeCell(nextFace, nextPos);  
        
        void EdgeOverlap(CubeFace nextFace2,CubeFace previousFace, int nextPositionX, int nextPositionY,Vector2Int? direction = null)
        {
            nextFace =  nextFace2;
            nextPos.x = nextPositionX;
            nextPos.y = nextPositionY;
            cubeRotator.StartRotationProcess(previousFace, nextFace);
            if (direction != null)
                _direction = direction.Value;
        }
    }  
    private async void GameOver()  
    {  
        GameData.Instance.playerWon = false;
        GameData.Instance.gameStarted = false;
        SoundManager.Instance.PlaySound(loseSound);
        await Task.Delay(2000);
        SceneManager.LoadScene("GameEndMenu");
    }  
    
    public void Grow(int amount) => _segmentsToGrow += amount;  

    public void OnMove(InputAction.CallbackContext context)  
    {  
        _moveInput = context.ReadValue<Vector2>();
        
        ApplyControlsInversion(ref _moveInput);
        
        var newDirection = GetNewDirection(_moveInput);
        
        if(IsOppositeDirection(newDirection, _direction) && _segments.Count != 1) return;
        if (context.phase == InputActionPhase.Started && newDirection != _direction)
        {
            SoundManager.Instance.PlaySound(changeMoveSound);
        }
        _direction = newDirection;
    }
}
