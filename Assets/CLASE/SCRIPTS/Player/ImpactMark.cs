using Fusion;
using UnityEngine;

public class ImpactMark : NetworkBehaviour
{
    [SerializeField] private float duration = 8f;
    private TickTimer despawnTimer;

    public override void Spawned()
    {
        despawnTimer = TickTimer.CreateFromSeconds(Runner, duration);
    }

    public override void FixedUpdateNetwork()
    {
        if (Object.HasStateAuthority && despawnTimer.Expired(Runner))
        {
            Runner.Despawn(Object);
        }
    }
}