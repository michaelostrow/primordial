using UnityEngine;
using UnityEngine.UI;

public class NPCHealthBar : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NPCHealth health;
    [SerializeField] private Slider slider;

    [Header("Behavior")]
    [SerializeField] private bool faceCamera = true;

    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (health != null && slider != null) {
            slider.value = health.HealthFraction;
        }

        if (faceCamera && mainCamera != null)
            transform.rotation = mainCamera.transform.rotation;
    }
}
