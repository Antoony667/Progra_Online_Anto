using Fusion;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance;

    private bool matchEnded = false;
    private bool estaSpawnedEnRed;

    public bool PartidaIniciada
    {
        get { return estaSpawnedEnRed && MatchStarted; }
    }

    [Networked]
    public NetworkBool MatchStarted { get; private set; }

    [Networked, Capacity(10)]
    public NetworkDictionary<PlayerRef, int> EliminacionesPorJugador => default;

    [Networked, Capacity(10)]
    public NetworkDictionary<PlayerRef, int> JugadoresEliminados => default;

    private void Awake()
    {
        Instance = this;
    }

    public override void Spawned()
    {
        estaSpawnedEnRed = true;

        if (Object.HasStateAuthority)
        {
            MatchStarted = false;
            matchEnded = false;

            EliminacionesPorJugador.Clear();
            JugadoresEliminados.Clear();
        }
    }

    public void PlayerDied(PlayerRef victim, PlayerRef killer)
    {
        if (!Object.HasStateAuthority || matchEnded)
            return;

        int yaEliminado = 0;

        if (JugadoresEliminados.TryGet(
            victim,
            out yaEliminado
        ) && yaEliminado == 1)
        {
            return;
        }

        JugadoresEliminados.Set(victim, 1);

        if (killer != PlayerRef.None)
        {
            int eliminacionesActuales = 0;

            EliminacionesPorJugador.TryGet(
                killer,
                out eliminacionesActuales
            );

            EliminacionesPorJugador.Set(
                killer,
                eliminacionesActuales + 1
            );
        }

        string victimName = $"Jugador {victim.PlayerId}";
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

        RPC_ShowKill(killMessage, killer);

        PlayerRef winner = FindLastAlivePlayer();

        if (winner != PlayerRef.None)
        {
            matchEnded = true;
            MatchStarted = false;

            RPC_EndMatch(
                winner,
                victim,
                killer
            );
        }
        else
        {
            RPC_ShowLossForEliminated(
                victim,
                killer
            );
        }

        NetworkObject victimObject =
            Runner.GetPlayerObject(victim);

        if (victimObject != null &&
            victimObject.IsValid)
        {
            Runner.Despawn(victimObject);
        }
    }

    private PlayerRef FindLastAlivePlayer()
    {
        PlayerRef lastAlivePlayer = PlayerRef.None;
        int alivePlayers = 0;

        foreach (PlayerRef player in Runner.ActivePlayers)
        {
            int eliminado = 0;

            JugadoresEliminados.TryGet(
                player,
                out eliminado
            );

            if (eliminado == 0)
            {
                alivePlayers++;
                lastAlivePlayer = player;
            }
        }

        return alivePlayers == 1
            ? lastAlivePlayer
            : PlayerRef.None;
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_ShowKill(
        string message,
        PlayerRef killer)
    {
        Debug.Log(message);

        if (GameUI.Instance != null)
        {
            GameUI.Instance.ShowKill(message);
        }

        if (killer != PlayerRef.None &&
            Runner.LocalPlayer == killer)
        {
            PlayFabManager playFabManager =
                FindFirstObjectByType<PlayFabManager>();

            if (playFabManager != null)
            {
                playFabManager.SumarEliminacion();
            }
        }
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_ShowLossForEliminated(
        PlayerRef victim,
        PlayerRef killer)
    {
        if (Runner.LocalPlayer != victim ||
            GameUI.Instance == null)
        {
            return;
        }

        string causa;

        if (killer == PlayerRef.None)
        {
            causa = "La tormenta te eliminó.";
        }
        else
        {
            causa =
                $"El Jugador {killer.PlayerId} te eliminó.";
        }

        GameUI.Instance.ShowWinner(
            "PERDISTE LA PARTIDA"
        );

        GameUI.Instance.ShowResultDetails(causa);
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_EndMatch(
        PlayerRef winner,
        PlayerRef victim,
        PlayerRef killer)
    {
        string message;
        string causa;

        if (Runner.LocalPlayer == winner)
        {
            message = "GANASTE LA PARTIDA";

            if (killer == PlayerRef.None)
            {
                causa =
                    $"El Jugador {victim.PlayerId} fue eliminado por la tormenta.";
            }
            else
            {
                causa =
                    $"Eliminaste al Jugador {victim.PlayerId}.";
            }

            PlayFabManager playFabManager =
                FindFirstObjectByType<PlayFabManager>();

            if (playFabManager != null)
            {
                playFabManager.SumarVictoria();
            }
        }
        else if (Runner.LocalPlayer == victim)
        {
            message = "PERDISTE LA PARTIDA";

            if (killer == PlayerRef.None)
            {
                causa = "La tormenta te eliminó.";
            }
            else
            {
                causa =
                    $"El Jugador {killer.PlayerId} te eliminó.";
            }
        }
        else
        {
            // Ya había muerto antes y su pantalla
            // de derrota ya está mostrada.
            return;
        }

        if (GameUI.Instance != null)
        {
            GameUI.Instance.ShowWinner(message);
            GameUI.Instance.ShowResultDetails(causa);
        }
    }

    public void TryStartMatch(int playerCount)
    {
        if (!Object.HasStateAuthority || MatchStarted)
            return;

        if (Runner.SessionInfo == null ||
            !Runner.SessionInfo.IsValid)
        {
            return;
        }

        int jugadoresNecesarios =
            Runner.SessionInfo.MaxPlayers;

        if (playerCount < jugadoresNecesarios)
            return;

        MatchStarted = true;

        Runner.SessionInfo.IsOpen = false;
        Runner.SessionInfo.IsVisible = false;
    }

    private void ActualizarMarcador()
    {
        if (GameUI.Instance == null)
            return;

        string textoMarcador = "PUNTUACIÓN\n\n";

        foreach (PlayerRef jugador in Runner.ActivePlayers)
        {
            int eliminaciones = 0;

            EliminacionesPorJugador.TryGet(
                jugador,
                out eliminaciones
            );

            textoMarcador +=
                "Jugador " + jugador.PlayerId +
                "  -  Eliminaciones: " +
                eliminaciones + "\n";
        }

        GameUI.Instance.UpdateScoreboard(textoMarcador);
    }

    public override void Render()
    {
        if (GameUI.Instance == null)
            return;

        if (!MatchStarted)
        {
            GameUI.Instance.SetScoreboardVisible(false);
            return;
        }

        GameUI.Instance.SetWaitingForPlayer(false);
        GameUI.Instance.SetScoreboardVisible(true);

        ActualizarMarcador();
    }
}