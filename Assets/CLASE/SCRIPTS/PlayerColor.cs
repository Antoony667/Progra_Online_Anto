using Fusion;
using UnityEngine;

public class PlayerColor : NetworkBehaviour
{
    private SkinnedMeshRenderer[] skinRenderers;

    [Networked]
    private int colorId { get; set; }

    public override void Spawned()
    {
        skinRenderers =
            GetComponentsInChildren<SkinnedMeshRenderer>(true);

        if (Object.HasInputAuthority)
        {
            RPC_SetColor(
                ObtenerColorId(
                    PlayFabManager.ColorPersonaje
                )
            );
        }
    }

    public override void Render()
    {
        AplicarColor(
            ObtenerColor(colorId)
        );
    }

    private int ObtenerColorId(string color)
    {
        switch (color)
        {
            case "Rojo":
                return 1;

            case "Verde":
                return 2;

            default:
                return 0;
        }
    }

    private Color ObtenerColor(int id)
    {
        switch (id)
        {
            case 1:
                return Color.red;

            case 2:
                return Color.green;

            default:
                return Color.blue;
        }
    }

    [Rpc(
        RpcSources.InputAuthority,
        RpcTargets.StateAuthority
    )]
    private void RPC_SetColor(int nuevoColorId)
    {
        colorId = nuevoColorId;
    }

    private void AplicarColor(Color color)
    {
        foreach (SkinnedMeshRenderer skinRenderer in skinRenderers)
        {
            foreach (Material material in skinRenderer.materials)
            {
                if (material.HasProperty("_BaseColor"))
                {
                    material.SetColor(
                        "_BaseColor",
                        color
                    );
                }
                else if (material.HasProperty("_Color"))
                {
                    material.SetColor(
                        "_Color",
                        color
                    );
                }
            }
        }
    }
}