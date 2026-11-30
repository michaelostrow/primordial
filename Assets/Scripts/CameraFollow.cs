using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Position")]
    [SerializeField] private float height = 13f;      // How high above the player
    [SerializeField] private float smoothSpeed = 8f;  // How snappy the follow feels

    // The XZ offset if you want the camera slightly behind the player.
    // Leave at (0, 0, 0) for a perfectly centered overhead view.
    [SerializeField] private Vector3 flatOffset = new Vector3(0, 0, 17f);

    private void LateUpdate()
    {
        if (target == null) return;

        // Desired position: directly above the player (plus any flat offset)
        Vector3 desiredPosition = new Vector3(
            target.position.x + flatOffset.x,
            height,
            target.position.z + flatOffset.z
        );

        // Smoothly move toward the desired position
        // Mathf.Lerp-ing per frame like this is simple and good enough for a fixed camera
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        transform.LookAt(target);
    }
}