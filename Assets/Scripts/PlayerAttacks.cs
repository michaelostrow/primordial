using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class RangedAttack
{
    public string attackName = "Attack";
    public float range = 8f;
    public float cooldown = 2f;
    public float damage = 10f;

    [HideInInspector] public float cooldownRemaining;

    public bool IsReady => cooldownRemaining <= 0f;
}

public class PlayerAttacks : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private NPCHealth target;

    [Header("Attack 1 (Q)")]
    [SerializeField] private RangedAttack attack1 = new RangedAttack
    {
        attackName = "Quick Shot",
        range = 10f,
        cooldown = 1.5f,
        damage = 8f
    };

    [Header("Attack 2 (E)")]
    [SerializeField] private RangedAttack attack2 = new RangedAttack
    {
        attackName = "Heavy Shot",
        range = 6f,
        cooldown = 4f,
        damage = 25f
    };

    public RangedAttack Attack1 => attack1;
    public RangedAttack Attack2 => attack2;

    private void Update()
    {
        TickCooldown(attack1);
        TickCooldown(attack2);

        if (Keyboard.current == null) return;

        if (Keyboard.current.qKey.wasPressedThisFrame)
            TryUseAttack(attack1);

        if (Keyboard.current.eKey.wasPressedThisFrame)
            TryUseAttack(attack2);
    }

    private void TickCooldown(RangedAttack attack)
    {
        if (attack.cooldownRemaining > 0f)
            attack.cooldownRemaining -= Time.deltaTime;
    }

    private void TryUseAttack(RangedAttack attack)
    {
        if (!attack.IsReady) return;

        if (target == null)
        {
            Debug.LogWarning($"{attack.attackName}: no target assigned.");
            return;
        }

        float distance = Vector3.Distance(transform.position, target.transform.position);
        if (distance > attack.range)
        {
            Debug.Log($"{attack.attackName}: target out of range ({distance:F1}/{attack.range}).");
            return;
        }

        target.TakeDamage(attack.damage);
        attack.cooldownRemaining = attack.cooldown;
    }
}
