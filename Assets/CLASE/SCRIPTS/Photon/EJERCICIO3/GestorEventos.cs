using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GestorEventos : MonoBehaviour
{
    public event Action alDisparar;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            alDisparar?.Invoke();
        }
    }
}