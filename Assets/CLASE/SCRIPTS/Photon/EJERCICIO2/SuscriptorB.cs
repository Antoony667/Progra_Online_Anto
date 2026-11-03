using UnityEngine;

public class SuscriptorB : MonoBehaviour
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
        Debug.Log("Suscriptor B reaccionó");

        emisorDinamico.alOcurrir -= Actuar;
    }
}