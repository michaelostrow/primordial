using UnityEngine;
using TMPro;
 
public class AttackCooldownUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerAttacks playerAttacks;
    [SerializeField] private TextMeshProUGUI attack1Label;
    [SerializeField] private TextMeshProUGUI attack2Label;
 
    private void Update()
    {
        if (playerAttacks == null) return;
 
        UpdateLabel(attack1Label, "Q", playerAttacks.Attack1);
        UpdateLabel(attack2Label, "E", playerAttacks.Attack2);
    }
 
    private void UpdateLabel(TextMeshProUGUI label, string key, RangedAttack attack)
    {
        if (label == null) return;
 
        label.text = attack.IsReady
            ? $"{key}: Ready"
            : $"{key}: {attack.cooldownRemaining:F1}s";
    }
}
 