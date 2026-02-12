using UnityEngine;

public class Grid3D : MonoBehaviour
{
    public int size = 8;
    public float cellSize = 1f;

    public Vector3 ToWorld(CubeCell cell)
    {
        var half = size / 2f;
        var x = (cell.Position.x - half + 0.5f) * cellSize;
        var y = (cell.Position.y - half + 0.5f) * cellSize;

        return cell.Face switch
        {
            CubeFace.Front  => transform.TransformPoint(new Vector3(x, y, half * cellSize)),
            CubeFace.Back   => transform.TransformPoint(new Vector3(-x, y, -half * cellSize)),
            CubeFace.Left   => transform.TransformPoint(new Vector3(half * cellSize, y, -x)),
            CubeFace.Right  => transform.TransformPoint(new Vector3(-half * cellSize, y, x)),
            CubeFace.Top    => transform.TransformPoint(new Vector3(x, half * cellSize, -y)),
            CubeFace.Bottom => transform.TransformPoint(new Vector3(x, -half * cellSize, y)),
            _               => transform.position
        };
    }
}