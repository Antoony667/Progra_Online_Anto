using UnityEngine;

public class EscuchaMensaje : MonoBehaviour
{
    public ActivadorMensaje activadorMensaje;

    private void OnEnable()
    {
        activadorMensaje.alSaludar += ResponderSaludo;
    }

    private void OnDisable()
    {
        activadorMensaje.alSaludar -= ResponderSaludo;
    }

    private void ResponderSaludo()
    {
        Debug.Log("Hola, el evento fue activado");
    }
}

