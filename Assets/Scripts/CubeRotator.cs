using UnityEngine;

public class CubeRotator : MonoBehaviour
{
    public SnakeController snake;
    
    private const float RotationSpeed = 540f; 
    private const float VectorDotThreshold = 0.98f;
    
    private Quaternion _targetRotationQuaternion; 
    private bool _isRotating;
    
    private void Start()
    {
        transform.localRotation = Quaternion.identity; 
        _targetRotationQuaternion = Quaternion.identity;
    }

    private void Update()
    {
        if (!_isRotating) return;
        
        CheckControls();
        Rotate();
    }

    private void Rotate()
    {
        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation, 
            _targetRotationQuaternion, 
            RotationSpeed * Time.deltaTime
        );

        if (transform.localRotation == _targetRotationQuaternion)
            _isRotating = false;
    }
    
    private Vector3 GetLocalNormal(CubeFace face)
    {
        return face switch
        {
            CubeFace.Front => Vector3.forward,
            CubeFace.Back => Vector3.back,
            CubeFace.Left => Vector3.right,
            CubeFace.Right => Vector3.left,
            CubeFace.Top => Vector3.up,
            CubeFace.Bottom => Vector3.down,
            _ => Vector3.zero
        };
    }

    private void CheckControls()
    {
        snake.ControlsInvert.Invert(false);
        snake.ControlsInvert.Swap = false;
        Debug.Log("----------------");
        var localUp = snake.transform.up;
        var localForward = snake.transform.forward;
        var localRight = snake.transform.right;
        Debug.Log(VectorToString(localUp));
        Debug.Log(VectorToString(localForward));
        Debug.Log(VectorToString(localRight));
        // --- LocalUp = Down ---
       if (Vector3.Dot(localUp, Vector3.down) > VectorDotThreshold)
       {
           snake.ControlsInvert.Invert(true);
       }
       
       // --- LocalUp = Forward ---
       if (Vector3.Dot(localUp, Vector3.forward) > VectorDotThreshold)
       {
           snake.ControlsInvert.Swap = true;
           
           if (Vector3.Dot(localForward, Vector3.right) > VectorDotThreshold &&
               Vector3.Dot(localRight, Vector3.up) > VectorDotThreshold)
           {
               snake.ControlsInvert.InvertX = true;
           }
           
           if (Vector3.Dot(localForward, Vector3.left) > VectorDotThreshold && 
               Vector3.Dot(localRight, Vector3.down) > VectorDotThreshold)
           {
               snake.ControlsInvert.InvertY = true;
           }
           
           if (Vector3.Dot(localForward, Vector3.down) > VectorDotThreshold && 
               Vector3.Dot(localRight, Vector3.right) > VectorDotThreshold)
           {
               snake.ControlsInvert.Swap = false;
           }
           
           if (Vector3.Dot(localForward, Vector3.up) > VectorDotThreshold &&
               Vector3.Dot(localRight, Vector3.left) > VectorDotThreshold)
           {
                   snake.ControlsInvert.Swap = false;
                   snake.ControlsInvert.Invert(true);
           }
       }
       
       // --- LocalUp = Back ---
       if (Vector3.Dot(localUp, Vector3.back) > VectorDotThreshold)
       {
           snake.ControlsInvert.Swap = true;

           if (Vector3.Dot(localForward, Vector3.up) > VectorDotThreshold &&
               Vector3.Dot(localRight, Vector3.right) > VectorDotThreshold)
           {
               snake.ControlsInvert.Swap = false;
           }
           
           if (Vector3.Dot(localForward, Vector3.down) > VectorDotThreshold &&
               Vector3.Dot(localRight, Vector3.left) > VectorDotThreshold)
           {
                   snake.ControlsInvert.Swap = false;
                   snake.ControlsInvert.Invert(true);
           }
           
           if (Vector3.Dot(localForward, Vector3.back) > VectorDotThreshold &&
               Vector3.Dot(localRight, Vector3.up) > VectorDotThreshold)
           {
               snake.ControlsInvert.InvertX = true;
           }
           
           if (Vector3.Dot(localForward, Vector3.right) > VectorDotThreshold &&
               Vector3.Dot(localRight, Vector3.down) > VectorDotThreshold)
           {
               snake.ControlsInvert.InvertY = true;
           }
           
           if (Vector3.Dot(localForward, Vector3.left) > VectorDotThreshold &&
               Vector3.Dot(localRight, Vector3.up) > VectorDotThreshold)
           {
               snake.ControlsInvert.InvertX = true;
           }
       }
       
       // --- LocalUp = Left ---
       if (Vector3.Dot(localUp, Vector3.left) > VectorDotThreshold)
       {
           snake.ControlsInvert.Swap = true;
           
           if (Vector3.Dot(localForward, Vector3.up) > VectorDotThreshold &&
               Vector3.Dot(localRight, Vector3.back) > VectorDotThreshold)
           {
               snake.ControlsInvert.InvertX = true;
           }
           
           if (Vector3.Dot(localForward, Vector3.back) > VectorDotThreshold &&
               Vector3.Dot(localRight, Vector3.down) > VectorDotThreshold)
           {
               snake.ControlsInvert.InvertX = true;
           }
           
           if (Vector3.Dot(localForward, Vector3.down) > VectorDotThreshold &&
               Vector3.Dot(localRight, Vector3.forward) > VectorDotThreshold)
           {
               snake.ControlsInvert.InvertX = true;
           }
           
           if (Vector3.Dot(localForward, Vector3.forward) > VectorDotThreshold &&
               Vector3.Dot(localRight, Vector3.up) > VectorDotThreshold)
           {
               snake.ControlsInvert.InvertX = true;
           }
       }
       
       // --- LocalUp = Right ---
       if (Vector3.Dot(localUp, Vector3.right) > VectorDotThreshold)
       {
           snake.ControlsInvert.Swap = true;
           
           if (Vector3.Dot(localForward, Vector3.up) > VectorDotThreshold &&
               Vector3.Dot(localRight, Vector3.forward) > VectorDotThreshold)
           {
               snake.ControlsInvert.InvertY = true;
           }
           
           if (Vector3.Dot(localForward, Vector3.down) > VectorDotThreshold &&
               Vector3.Dot(localRight, Vector3.back) > VectorDotThreshold)
           {
               snake.ControlsInvert.InvertY = true;
           }
           
           if (Vector3.Dot(localForward, Vector3.forward) > VectorDotThreshold &&
               Vector3.Dot(localRight, Vector3.down) > VectorDotThreshold)
           {
               snake.ControlsInvert.InvertY = true;
           }
           if (Vector3.Dot(localForward, Vector3.back) > VectorDotThreshold &&
               Vector3.Dot(localRight, Vector3.up) > VectorDotThreshold)
           {
               snake.ControlsInvert.InvertY = true;
           }
       }
    }
    
    public void StartRotationProcess(CubeFace currentFace, CubeFace nextFace)
    {
        const float angle = 90f;
        
        var currentLocalNormal = GetLocalNormal(currentFace);
        var nextLocalNormal = GetLocalNormal(nextFace);
        var rotationAxis = Vector3.Cross(currentLocalNormal, nextLocalNormal);
        var rotationDelta = Quaternion.AngleAxis(-angle, rotationAxis);
        
        _targetRotationQuaternion = transform.localRotation * rotationDelta;
        _isRotating = true;
    }

    public string VectorToString(Vector3 vector)
    {
        if (Vector3.Dot(vector, Vector3.forward) > VectorDotThreshold)
        {
            return "forward";
        }
        if (Vector3.Dot(vector, Vector3.back) > VectorDotThreshold)
        {
            return "back";
        }
        if (Vector3.Dot(vector, Vector3.up) > VectorDotThreshold)
        {
            return "up";
        }
        if (Vector3.Dot(vector, Vector3.down) > VectorDotThreshold)
        {
            return "down";
        }
        if (Vector3.Dot(vector, Vector3.left) > VectorDotThreshold)
        {
            return "left";
        }
        if (Vector3.Dot(vector, Vector3.right) > VectorDotThreshold)
        {
            return "right";
        }
        return "Unknown";
    }
}