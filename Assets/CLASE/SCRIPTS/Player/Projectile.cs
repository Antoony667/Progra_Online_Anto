using Fusion;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Projectile : NetworkBehaviour
{
    [SerializeField] private NetworkPrefabRef impactMarkPrefab;
    [SerializeField] private float lifeTime = 5f;

    [Header("Damage")]
    [SerializeField] private int damage = 20;

    [Networked]
    private Vector3 NetworkPosition { get; set; }

    [Networked]
    private Quaternion NetworkRotation { get; set; }

    private Rigidbody rb;
    private TickTimer life;

    public override void Spawned()
    {
        rb = GetComponent<Rigidbody>();

        rb.isKinematic =
            !Object.HasStateAuthority;

        life = TickTimer.CreateFromSeconds(
            Runner,
            lifeTime
        );
    }

    public override void FixedUpdateNetwork()
    {
        if (Object.HasStateAuthority)
        {
            NetworkPosition = rb.position;
            NetworkRotation = rb.rotation;

            if (life.Expired(Runner))
            {
                Runner.Despawn(Object);
                return;
            }
        }
        else
        {
            transform.position = NetworkPosition;
            transform.rotation = NetworkRotation;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!Object.HasStateAuthority)
            return;
      
        Health health =
            collision.collider.GetComponentInParent<Health>();

        if (health != null)
        {
            health.TakeDamage(
                damage,
                Object.InputAuthority
            );
        }

        ContactPoint contact =
            collision.GetContact(0);

        if (impactMarkPrefab.IsValid)
        {
            Runner.Spawn(
                impactMarkPrefab,
                contact.point,
                Quaternion.LookRotation(contact.normal)
            );
        }

        Runner.Despawn(Object);
    }
}