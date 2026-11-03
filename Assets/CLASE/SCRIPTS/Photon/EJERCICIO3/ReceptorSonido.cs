using UnityEngine;

public class ReceptorSonido : MonoBehaviour
{
    public GestorEventos gestorEventos;

    private void OnEnable()
    {
        gestorEventos.alDisparar += Responder;
    }

    private void OnDisable()
    {
        gestorEventos.alDisparar -= Responder;
    }

    private void Responder()
    {
        Debug.Log("Sonido reaccionó al evento");
    }
}
