using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class EmisorDinamico : MonoBehaviour
{
    public event Action alOcurrir;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            alOcurrir?.Invoke();
        }
    }
}