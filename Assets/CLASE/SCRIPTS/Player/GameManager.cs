using Fusion;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance;

    private bool matchEnded = false;

    private void Awake()
    {
        Instance = this;
    }

    public void PlayerDied(PlayerRef victim, PlayerRef killer)
    {
        if (!Object.HasStateAuthority)
            return;
      
        if (matchEnded)
            return;

        matchEnded = true;

        string victimName =
            $"Jugador {victim.PlayerId}";

        string killMessage;

      
     
        if (killer == PlayerRef.None)
        {
            killMessage =
                $"La tormenta mató a {victimName}";
        }

        else
        {
            string killerName =
                $"Jugador {killer.PlayerId}";

            killMessage =
                $"{killerName} mató a {victimName}";
        }

      
        RPC_ShowKill(killMessage);

        
        PlayerRef winner =
            FindAlivePlayer(victim);

        string winnerMessage;

        if (winner != PlayerRef.None)
        {
            winnerMessage =
                $"Jugador {winner.PlayerId} ganó la partida";
        }
        else
        {
            winnerMessage =
                "Partida terminada";
        }

        
        RPC_EndMatch(winnerMessage);
  
        NetworkObject victimObject =
            Runner.GetPlayerObject(victim);

        if (victimObject != null &&
            victimObject.IsValid)
        {
            Runner.Despawn(victimObject);
        }
    }

    private PlayerRef FindAlivePlayer(PlayerRef deadPlayer)
    {
        foreach (PlayerRef player in Runner.ActivePlayers)
        {
            if (player != deadPlayer)
            {
                return player;
            }
        }

        return PlayerRef.None;
    }


    [Rpc(
        RpcSources.StateAuthority,
        RpcTargets.All
    )]
    private void RPC_ShowKill(string message)
    {
        Debug.Log(message);

        if (GameUI.Instance != null)
        {
            GameUI.Instance.ShowKill(message);
        }
    }


    [Rpc(
        RpcSources.StateAuthority,
        RpcTargets.All
    )]
    private void RPC_EndMatch(string message)
    {
        Debug.Log(message);

        if (GameUI.Instance != null)
        {
            GameUI.Instance.ShowWinner(message);
        }

        PhotonManager photonManager =
            FindFirstObjectByType<PhotonManager>();

        if (photonManager != null)
        {          
            photonManager.ReturnToMenuAfterDelay(5f);
        }
    }
}