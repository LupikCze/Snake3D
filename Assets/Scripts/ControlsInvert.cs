using UnityEngine;

public class ControlsInvert
{
    public bool InvertX = false;
    public bool InvertY = false;
    public bool Swap = false;

    public void Invert(bool invert)
    {
        InvertX = invert;
        InvertY = invert;
    }
}