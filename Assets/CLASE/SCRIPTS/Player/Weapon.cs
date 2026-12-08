using Fusion;
using UnityEngine;

public abstract class Weapon : NetworkBehaviour
{
    public ShootType shootType;

    [Header("Weapon Stats")]
    public int damage;
    public int actualAmmo;
    public int magazineSize;
    public int maxAmmoCapacity;

    [Header("References")]
    public NetworkPrefabRef projectilePrefab;
    public Transform shootPoint;

    [Header("Raycast")]
    public float rayDistance = 100f;
    public LayerMask hitLayers;

    [Header("Projectile")]
    public float projectileForce = 25f;

    private NetworkButtons previousButtons;

    public override void FixedUpdateNetwork()
    {
        if (GameManager.Instance == null ||
    !GameManager.Instance.PartidaIniciada)
        {
            return;
        }

        if (!GetInput(out NetworkInfoData input))
        {
            return;
        }

        
        bool shootPressed =
            input.buttons.WasPressed(
                previousButtons,
                (int)InputButton.Shoot
            );

        
        bool reloadPressed =
            input.buttons.WasPressed(
                previousButtons,
                (int)InputButton.Reload
            );

        
        previousButtons = input.buttons;

       
        if (shootPressed)
        {
            if (shootType == ShootType.Raycast)
            {
                RaycastShoot();
            }
            else
            {
                PhysicShoot();
            }
        }

       
        if (reloadPressed)
        {
            Reload();
        }
    }

    public abstract void RaycastShoot();

    public abstract void PhysicShoot();

    public abstract void Reload();
}

public enum ShootType
{
    Raycast,
    Physic
}