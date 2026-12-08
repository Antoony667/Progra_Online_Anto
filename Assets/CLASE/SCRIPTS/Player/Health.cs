using Fusion;
using UnityEngine;

public class Health : NetworkBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 100;

    [Networked]
    public int ActualHealth { get; private set; }

    [Networked]
    public NetworkBool IsDead { get; private set; }

    public override void Spawned()
    {
        if (Object.HasStateAuthority)
        {
            ActualHealth = maxHealth;
            IsDead = false;
        }
    }

    public override void Render()
    {
        if (Object.HasInputAuthority && GameUI.Instance != null)
        {
            GameUI.Instance.ShowHealthHUD();

            GameUI.Instance.UpdateHealth(
                ActualHealth,
                maxHealth
            );
        }
    }

    public void TakeDamage(int damage, PlayerRef attacker)
    {
        if (!Object.HasStateAuthority)
            return;

        if (IsDead)
            return;

        ActualHealth -= damage;

        ActualHealth = Mathf.Clamp(
            ActualHealth,
            0,
            maxHealth
        );

        Debug.Log(
            $"Jugador {Object.InputAuthority.PlayerId} " +
            $"tiene {ActualHealth} de vida."
        );

        if (ActualHealth <= 0)
        {
            Die(attacker);
        }
    }

    private void Die(PlayerRef attacker)
    {
        if (IsDead)
            return;

        IsDead = true;

        Debug.Log(
            $"{attacker} mató a {Object.InputAuthority}"
        );

        if (GameManager.Instance != null)
        {
            GameManager.Instance.PlayerDied(
                Object.InputAuthority,
                attacker
            );
        }
    }
}