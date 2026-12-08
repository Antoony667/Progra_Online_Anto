using Fusion;
using Fusion.Sockets;
using TMPro;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PhotonManager : MonoBehaviour, INetworkRunnerCallbacks
{
    private NetworkRunner networkRunner;

    [Header("Player")]
    [SerializeField] private UnityEvent onPlayerJoined;
    [SerializeField] private NetworkPrefabRef playerPrefab;
    [SerializeField] private UnityEvent eventos;

    public static event Action onSessionListUpdated;
    public static List<SessionInfo> sessionList =
        new List<SessionInfo>();

    [Header("UI")]
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject connectingPanel;
    [SerializeField] private GameObject colorSelectionPanel;
    [SerializeField] private GameObject canvasGameplay;
    [SerializeField] private TMP_InputField serverNameInput;
    [SerializeField] private TMP_Dropdown maxPlayersDropdown;
    [SerializeField] private Toggle privatePartyToggle;
    [SerializeField] private TMP_InputField joinSessionNameInput;

    [Header("Projectile Prefabs")]
    [SerializeField] private NetworkPrefabRef projectilePrefab;
    [SerializeField] private NetworkPrefabRef impactMarkPrefab;
    [SerializeField] private NetworkPrefabRef impactEffectPrefab;

    private readonly Dictionary<PlayerRef, NetworkObject> players =
        new Dictionary<PlayerRef, NetworkObject>();

    private bool conectando;
    private bool regresandoAlMenu;
    private bool enPartida;

    private enum AccionDespuesDeColor
    {
        Ninguna,
        CrearPartida,
        PartidaRapida,
        CrearLobbyPersonalizado,
        UnirseASesion
    }

    private AccionDespuesDeColor accionPendiente;
    private string sesionPendiente;

    private static bool reintentarConexionAlCargar;

    private void Awake()
    {
        networkRunner = GetComponent<NetworkRunner>();
        networkRunner.ProvideInput = true;
    }

    private async void Update()
    {
        if (Input.anyKeyDown && !conectando)
        {
            conectando = true;

            startPanel.SetActive(false);

            await ConnectToServerLobby();
        }
    }

    public async Task ConnectToServerLobby()
    {
        connectingPanel.SetActive(true);

        StartGameResult result =
            await networkRunner.JoinSessionLobby(
                SessionLobby.Custom,
                "Lobby de pruebas para clase"
            );

        if (!result.Ok)
        {
            Debug.LogError(
                "No se pudo entrar al lobby: " +
                result.ShutdownReason
            );

            ErrorUI.Instance.ShowError(
                "No se pudo conectar a Photon. Reintentando..."
            );

            reintentarConexionAlCargar = true;

            await Task.Delay(2000);

            SceneManager.LoadScene(0);
            return;
        }

        Debug.Log("Conectado al lobby Photon.");

        connectingPanel.SetActive(false);

        if (GameSession.HasLoggedIn)
        {
            ShowMenuAfterLogin();
            return;
        }

        PlayFabManager playFabManager =
            FindFirstObjectByType<PlayFabManager>();

        if (playFabManager != null)
        {
            playFabManager.ShowLoginPanel();
        }
        else
        {
            Debug.LogError("No se encontró PlayFabManager.");
        }
    }

    public void ShowMenuAfterLogin()
    {
        menuPanel.SetActive(true);
    }

    public void OnConnectedToServer(NetworkRunner runner)
    {
    }

    public void OnSessionListUpdated(
        NetworkRunner runner,
        List<SessionInfo> sessionList)
    {
        PhotonManager.sessionList = sessionList;
        onSessionListUpdated?.Invoke();
    }

    private void Start()
    {
        networkRunner.AddCallbacks(this);

        if (reintentarConexionAlCargar)
        {
            reintentarConexionAlCargar = false;
            conectando = true;

            startPanel.SetActive(false);

            ConnectToServerLobby();
        }
    }

    private async Task<bool> StartGame(
        GameMode mode,
        string sessionName,
        int maxPlayers,
        bool isPrivate)
    {
        SceneRef gameScene = SceneRef.FromIndex(0);
        NetworkSceneInfo sceneInfo = new NetworkSceneInfo();

        sceneInfo.AddSceneRef(
            gameScene,
            LoadSceneMode.Additive
        );

        StartGameArgs startGameArgs = new StartGameArgs
        {
            GameMode = mode,
            SessionName = sessionName,
            Scene = sceneInfo,
            CustomLobbyName = "Lobby de pruebas para clase",
            IsVisible = !isPrivate,
            IsOpen = true
        };

        if (mode == GameMode.Host)
        {
            startGameArgs.PlayerCount = maxPlayers;
        }

        StartGameResult result =
            await networkRunner.StartGame(startGameArgs);

        if (!result.Ok)
        {
            Debug.LogError(
                $"No se pudo iniciar la partida: {result.ShutdownReason}"
            );

            ErrorUI.Instance.ShowError(
                "No se pudo entrar a esa sala. Regresando al inicio..."
            );

            await Task.Delay(2000);

            SceneManager.LoadScene(0);
            return false;
        }

        enPartida = true;

        if (canvasGameplay != null)
        {
            canvasGameplay.SetActive(true);
        }

        return true;
    }

    public async void StartGameAsClient()
    {
        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
        }

        await StartGame(
            GameMode.Client,
            "00001",
            2,
            false
        );
    }

    private string CrearNombreAleatorio()
    {
        const string caracteres =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        string nombre = "";

        for (int i = 0; i < 6; i++)
        {
            nombre += caracteres[
                UnityEngine.Random.Range(
                    0,
                    caracteres.Length
                )
            ];
        }

        return nombre;
    }

    public void MostrarSelectorParaCrearPartida()
    {
        accionPendiente =
            AccionDespuesDeColor.CrearPartida;

        colorSelectionPanel.SetActive(true);
    }

    public void MostrarSelectorParaQuickMatch()
    {
        accionPendiente =
            AccionDespuesDeColor.PartidaRapida;

        colorSelectionPanel.SetActive(true);
    }

    public void MostrarSelectorParaLobbyPersonalizado()
    {
        accionPendiente =
            AccionDespuesDeColor.CrearLobbyPersonalizado;

        colorSelectionPanel.SetActive(true);
    }

    public void MostrarSelectorParaUnirseASesion(
        string sessionName)
    {
        accionPendiente =
            AccionDespuesDeColor.UnirseASesion;

        sesionPendiente = sessionName;

        colorSelectionPanel.SetActive(true);
    }

    public void MostrarSelectorParaUnirsePorNombre()
    {
        string sessionName = joinSessionNameInput.text;

        if (string.IsNullOrWhiteSpace(sessionName))
        {
            ErrorUI.Instance.ShowError(
                "Escribe el nombre de la sala a la que quieres entrar."
            );
            return;
        }

        MostrarSelectorParaUnirseASesion(sessionName);
    }

    public void EjecutarAccionDespuesDeElegirColor()
    {
        colorSelectionPanel.SetActive(false);

        switch (accionPendiente)
        {
            case AccionDespuesDeColor.CrearPartida:
                StartGameAsHost();
                break;

            case AccionDespuesDeColor.PartidaRapida:
                JoinQuickMatch();
                break;

            case AccionDespuesDeColor.CrearLobbyPersonalizado:
                CreateCustomLobby();
                break;

            case AccionDespuesDeColor.UnirseASesion:
                JoinSession(sesionPendiente);
                break;
        }

        accionPendiente =
            AccionDespuesDeColor.Ninguna;

        sesionPendiente = "";
    }

    public async void StartGameAsHost()
    {
        string sessionName = CrearNombreAleatorio();
        int maxPlayers = 2;
        bool isPrivate = false;

        Debug.Log("Partida creada: " + sessionName);

        menuPanel.SetActive(false);
        connectingPanel.SetActive(true);

        await StartGame(
            GameMode.Host,
            sessionName,
            maxPlayers,
            isPrivate
        );

        if (GameUI.Instance != null)
        {
            GameUI.Instance.SetWaitingForPlayer(true);
        }

        connectingPanel.SetActive(false);
    }

    public async void JoinSession(string sessionName)
    {
        menuPanel.SetActive(false);
        connectingPanel.SetActive(true);

        await StartGame(
            GameMode.Client,
            sessionName,
            0,
            false
        );

        connectingPanel.SetActive(false);
    }

    public async void CreateCustomLobby()
    {
        string sessionName = serverNameInput.text;
        int maxPlayers = maxPlayersDropdown.value + 2;
        bool isPrivate = privatePartyToggle.isOn;

        if (string.IsNullOrWhiteSpace(sessionName))
        {
            ErrorUI.Instance.ShowError(
                "Escribe un nombre para crear tu lobby."
            );
            return;
        }

        Debug.Log(
            "Lobby personalizado creado: " +
            sessionName
        );

        menuPanel.SetActive(false);
        connectingPanel.SetActive(true);

        await StartGame(
            GameMode.Host,
            sessionName,
            maxPlayers,
            isPrivate
        );

        if (GameUI.Instance != null)
        {
            GameUI.Instance.SetWaitingForPlayer(true);
        }

        connectingPanel.SetActive(false);
    }

    public async void JoinQuickMatch()
    {
        connectingPanel.SetActive(true);

        await Task.Delay(1500);

        foreach (SessionInfo session in sessionList)
        {
            bool tieneEspacio =
                session.PlayerCount < session.MaxPlayers;

            if (session.IsOpen && tieneEspacio)
            {
                Debug.Log(
                    "Entrando a partida rápida: " +
                    session.Name
                );

                menuPanel.SetActive(false);

                await StartGame(
                    GameMode.Client,
                    session.Name,
                    0,
                    false
                );

                connectingPanel.SetActive(false);
                return;
            }
        }

        connectingPanel.SetActive(false);

        ErrorUI.Instance.ShowError(
            "No hay partidas disponibles con espacio."
        );
    }

    public void JoinSessionByName()
    {
        string sessionName = joinSessionNameInput.text;

        if (string.IsNullOrWhiteSpace(sessionName))
        {
            ErrorUI.Instance.ShowError(
                "Escribe el nombre de la sala a la que quieres entrar."
            );
            return;
        }

        JoinSession(sessionName);
    }

    public void OnInput(
        NetworkRunner runner,
        NetworkInput input)
    {
        if (InputManager.Instance == null)
        {
            return;
        }

        Vector2 mouseDelta =
            InputManager.Instance.GetMouseDelta();

        Vector2 movement =
            InputManager.Instance.GetMoveInput();

        NetworkInfoData data = new NetworkInfoData
        {
            movementAxis = movement,
            runInputPressed =
                InputManager.Instance.WasRunInputPressed(),
            movingBackwards = movement.y < 0f,
            movingOnXAxis =
                Mathf.Abs(movement.x) > 0.01f,
            mouseDeltaX = mouseDelta.x,
            mouseDeltaY = mouseDelta.y
        };

        data.buttons.Set(
            (int)InputButton.Shoot,
            InputManager.Instance.ConsumeShootRequest()
        );

        data.buttons.Set(
            (int)InputButton.Reload,
            InputManager.Instance.ConsumeReloadRequest()
        );

        input.Set(data);
    }

    public void OnPlayerJoined(
        NetworkRunner runner,
        PlayerRef player)
    {
        if (runner.IsServer)
        {
            Vector3 spawnPosition = new Vector3(
                players.Count * 3f,
                1f,
                0f
            );

            NetworkObject playerObject = runner.Spawn(
                playerPrefab,
                spawnPosition,
                Quaternion.identity,
                player
            );

            players[player] = playerObject;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.TryStartMatch(
                    players.Count
                );
            }

            runner.SetPlayerObject(
                player,
                playerObject
            );
        }

        onPlayerJoined?.Invoke();
    }

    public void OnPlayerLeft(
        NetworkRunner runner,
        PlayerRef player)
    {
        if (!players.TryGetValue(
            player,
            out NetworkObject playerObject
        ))
        {
            return;
        }

        if (runner.IsServer &&
            playerObject != null &&
            playerObject.IsValid)
        {
            runner.Despawn(playerObject);
        }

        players.Remove(player);
    }

    public void OnInputMissing(
        NetworkRunner runner,
        PlayerRef player,
        NetworkInput input)
    {
    }

    public void OnConnectFailed(
        NetworkRunner runner,
        NetAddress remoteAddress,
        NetConnectFailedReason reason)
    {
        Debug.LogError($"Falló la conexión: {reason}");
    }

    public void OnDisconnectedFromServer(
        NetworkRunner runner,
        NetDisconnectReason reason)
    {
    }

    public void OnShutdown(
        NetworkRunner runner,
        ShutdownReason shutdownReason)
    {
        if (regresandoAlMenu)
        {
            return;
        }

        if (enPartida)
        {
            MostrarErrorHostSalio();
        }
    }

    private async void MostrarErrorHostSalio()
    {
        ErrorUI.Instance.ShowError(
            "El host salió de la partida. Regresando al inicio..."
        );

        await Task.Delay(2000);

        SceneManager.LoadScene(0);
    }

    public void OnSceneLoadDone(NetworkRunner runner)
    {
    }

    public void OnSceneLoadStart(NetworkRunner runner)
    {
    }

    public void OnConnectRequest(
        NetworkRunner runner,
        NetworkRunnerCallbackArgs.ConnectRequest request,
        byte[] token)
    {
    }

    public void OnCustomAuthenticationResponse(
        NetworkRunner runner,
        Dictionary<string, object> data)
    {
    }

    public void OnHostMigration(
        NetworkRunner runner,
        HostMigrationToken hostMigrationToken)
    {
    }

    public void OnObjectEnterAOI(
        NetworkRunner runner,
        NetworkObject obj,
        PlayerRef player)
    {
    }

    public void OnObjectExitAOI(
        NetworkRunner runner,
        NetworkObject obj,
        PlayerRef player)
    {
    }

    public void OnReliableDataProgress(
        NetworkRunner runner,
        PlayerRef player,
        ReliableKey key,
        float progress)
    {
    }

    public void OnReliableDataReceived(
        NetworkRunner runner,
        PlayerRef player,
        ReliableKey key,
        ArraySegment<byte> data)
    {
    }

    public void OnUserSimulationMessage(
        NetworkRunner runner,
        SimulationMessagePtr message)
    {
    }

    public async void ReturnToGameMenu()
    {
        if (regresandoAlMenu)
        {
            return;
        }

        regresandoAlMenu = true;
        reintentarConexionAlCargar = true;

        if (networkRunner != null &&
            !networkRunner.IsShutdown)
        {
            await networkRunner.Shutdown();
        }

        Destroy(gameObject);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(0);
    }
}