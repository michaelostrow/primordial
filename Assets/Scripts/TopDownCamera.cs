using UnityEngine;

public class TopDownCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Framing (tweak these live in Play Mode)")]
    [SerializeField] private float height = 12f;
    [SerializeField] private float distanceBack = 8f;
    [SerializeField] private float pitchAngle = 55f; // 90 = straight down, lower = more angled

    [Header("Follow Feel")]
    [SerializeField] private float followSmoothTime = 0.15f;

    private Vector3 velocity;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 offset = Quaternion.Euler(0f, transform.eulerAngles.y, 0f)
                          * new Vector3(0f, height, -distanceBack);

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, followSmoothTime);

        transform.rotation = Quaternion.Euler(pitchAngle, transform.eulerAngles.y, 0f);
    }
}