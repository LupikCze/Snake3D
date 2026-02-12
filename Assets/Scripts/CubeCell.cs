using UnityEngine;

public class CubeCell
{
    public CubeFace Face;
    public Vector2Int Position;
    
    public CubeCell(CubeFace face, Vector2Int position)
    {
        Face = face;
        Position = position;
    }

    public override bool Equals(object obj)
    {
        if (obj is CubeCell other)
            return Face == other.Face && Position == other.Position;
        return false;
    }

    public override int GetHashCode()
    {
        return Face.GetHashCode() ^ Position.GetHashCode();
    }
}