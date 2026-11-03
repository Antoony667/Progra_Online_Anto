using UnityEngine;

public class ReceptorInterfaz : MonoBehaviour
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
        Debug.Log("UI reaccionó al evento");
    }
}