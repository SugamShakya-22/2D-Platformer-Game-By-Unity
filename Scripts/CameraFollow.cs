using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;   // Player
    public float smoothSpeed = 5f;
    public Vector3 offset;     // How far camera stays from player

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothed = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        // Follow BOTH X and Y, keep Z fixed
        transform.position = new Vector3(
            smoothed.x,
            smoothed.y,
            transform.position.z
        );
    }
}
