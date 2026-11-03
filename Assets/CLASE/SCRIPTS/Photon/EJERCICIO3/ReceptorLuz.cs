using UnityEngine;

public class ReceptorLuz : MonoBehaviour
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
        Debug.Log("Luz reaccionó al evento");
    }
}