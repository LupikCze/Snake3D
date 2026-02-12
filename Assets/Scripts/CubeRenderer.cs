using UnityEngine;

public class CubeRenderer : MonoBehaviour
{
    public float gapBetweenTiles = 0.15f;
    
    public Grid3D grid;
    public GameObject tilePrefab;

    private void Awake()
    {
        grid = GetComponent<Grid3D>();
    }

    private void Start()
    {
        GenerateCubeVisual();
    }
    

    private void GenerateCubeVisual()
    {
        for (var i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);

        foreach (CubeFace face in System.Enum.GetValues(typeof(CubeFace)))
        {
            var faceRoot = new GameObject(face.ToString());
            faceRoot.transform.SetParent(transform);
            faceRoot.transform.localPosition = Vector3.zero;
            faceRoot.transform.localRotation = Quaternion.identity;

            for (var y = 0; y < grid.size; y++)
            {
                for (var x = 0; x < grid.size; x++)
                {
                    var cell = new CubeCell(face, new Vector2Int(x, y));
                    var worldPos = grid.ToWorld(cell);

                    var tile = Instantiate(tilePrefab, worldPos, FaceRotation(face), faceRoot.transform);
                    tile.transform.localScale = new Vector3(
                        1f - gapBetweenTiles,
                        1f - gapBetweenTiles,
                        0.2f
                    );
                }
            }
        }
    }

    private Quaternion FaceRotation(CubeFace face) => face switch
    {
        CubeFace.Front  => Quaternion.Euler(0, 180, 0),
        CubeFace.Back   => Quaternion.identity,
        CubeFace.Left   => Quaternion.Euler(0, 90, 0),
        CubeFace.Right  => Quaternion.Euler(0, -90, 0),
        CubeFace.Top    => Quaternion.Euler(-90, 0, 0),
        CubeFace.Bottom => Quaternion.Euler(90, 0, 0),
        _               => Quaternion.identity
    };
    
}
