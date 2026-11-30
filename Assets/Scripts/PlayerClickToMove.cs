using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

[RequireComponent(typeof(NavMeshAgent))]
public class PlayerClickToMove : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;

    [Header("Movement Tuning")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float acceleration = 25f;
    [SerializeField] private float stoppingDistance = 0.1f;

    [SerializeField] private float angularSpeed = 1080f;

    [Header("Input")]
    [SerializeField] private LayerMask groundLayer;

    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = moveSpeed;
        agent.acceleration = acceleration;
        agent.stoppingDistance = stoppingDistance;

        agent.angularSpeed = angularSpeed;
        agent.updateRotation = true;

        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void Update()
    {
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            TryMoveToClickPoint();
        }

        ApplyInstantVelocity();
    }

    private void TryMoveToClickPoint()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundLayer))
        {
            agent.SetDestination(hit.point);
        }
    }

    private void ApplyInstantVelocity()
    {
        if (agent.hasPath && agent.remainingDistance > agent.stoppingDistance)
        {
            Vector3 desiredDirection = agent.desiredVelocity.normalized;
            agent.velocity = desiredDirection * moveSpeed;
        }
        else
        {
            agent.velocity = Vector3.zero;
        }
    }
}