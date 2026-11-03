using UnityEngine;

public class StormDamage : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Health>() != null)
        {
            Debug.Log(other.name + " entró a la tormenta");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<Health>() != null)
        {
            Debug.Log(other.name + " salió de la tormenta");
        }
    }
}