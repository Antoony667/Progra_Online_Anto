using UnityEngine;

public class SuscriptorA : MonoBehaviour
{
    public EmisorDinamico emisorDinamico;

    private void OnEnable()
    {
        emisorDinamico.alOcurrir += Actuar;
    }

    private void OnDisable()
    {
        emisorDinamico.alOcurrir -= Actuar;
    }

    private void Actuar()
    {
        Debug.Log("Suscriptor A reaccionó");
    }
}