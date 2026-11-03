using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ActivadorMensaje : MonoBehaviour
{
    public event Action alSaludar;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            alSaludar?.Invoke();
        }
    }
}