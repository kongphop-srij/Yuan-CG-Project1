using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;          // The player's transform
    public Vector3 offset;           // The distance between camera and player
    public float smoothTime = 0.3f;  // How long it takes to reach the target

    private Vector3 _currentVelocity = Vector3.zero;

    void Start()
    {
        // If you don't set an offset in the inspector, 
        // it captures the current distance at start.
        if (offset == Vector3.zero && target != null)
        {
            offset = transform.position - target.position;
        }
    }

    // LateUpdate is preferred for cameras to ensure the player 
    // has finished moving for the frame first.
    void LateUpdate()
    {
        if (target == null) return;

        // Calculate the desired position based on the fixed offset
        Vector3 targetPosition = target.position + offset;

        // Smoothly move the camera to that position
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref _currentVelocity, smoothTime);
    }
}