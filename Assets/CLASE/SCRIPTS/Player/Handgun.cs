using Fusion;
using UnityEngine;

public class Handgun : Weapon
{
    public override void RaycastShoot()
    {
        if (actualAmmo <= 0)
        {
            Debug.Log("Sin munici�n");
            return;
        }
        actualAmmo--;

        if (Physics.Raycast(shootPoint.position, shootPoint.forward, out RaycastHit hit, rayDistance, hitLayers))
        {
            Debug.Log("Le disparaste a: " + hit.collider.gameObject.name);
        }
    }

    public override void PhysicShoot()
    {
        if (actualAmmo <= 0)
        {
            Debug.Log("Sin munici�n");
            return;
        }
        actualAmmo--;

        if (Object.HasStateAuthority)
        {
            Runner.Spawn(projectilePrefab, shootPoint.position, shootPoint.rotation, Object.InputAuthority,
                (runner, obj) =>
                {
                    Rigidbody rb = obj.GetComponent<Rigidbody>();
                    if (rb != null)
                        rb.linearVelocity = shootPoint.forward * projectileForce;
                });
        }
    }

    public override void Reload()
    {
        int ammoNeeded = magazineSize - actualAmmo;
        if (maxAmmoCapacity <= 0 || ammoNeeded <= 0)
            return;

        if (maxAmmoCapacity >= ammoNeeded)
        {
            actualAmmo += ammoNeeded;
            maxAmmoCapacity -= ammoNeeded;
        }
        else
        {
            actualAmmo += maxAmmoCapacity;
            maxAmmoCapacity = 0;
        }
        Debug.Log("Recargando municion");
    }
}