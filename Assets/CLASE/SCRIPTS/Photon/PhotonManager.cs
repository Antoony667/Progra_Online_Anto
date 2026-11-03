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
    public static List<SessionInfo> sessionList = new List<SessionInfo>();

    [Header("UI")]
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject connectingPanel;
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

        await Task.Yield();

        await networkRunner.JoinSessionLobby(
            SessionLobby.Custom,
            "Lobby de pruebas para clase"
        );

        connectingPanel.SetActive(false);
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
    }

    private async Task StartGame(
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
        }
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

    public async void StartGameAsHost()
    {
        string sessionName = serverNameInput.text;
        int maxPlayers = maxPlayersDropdown.value + 2;
        bool isPrivate = privatePartyToggle.isOn;

        if (string.IsNullOrWhiteSpace(sessionName))
        {
            Debug.LogError("Escribe un nombre para la sesión.");
            return;
        }

        menuPanel.SetActive(false);
        connectingPanel.SetActive(true);

        await StartGame(
            GameMode.Host,
            sessionName,
            maxPlayers,
            isPrivate
        );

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

    public void JoinSessionByName()
    {
        string sessionName = joinSessionNameInput.text;

        if (string.IsNullOrWhiteSpace(sessionName))
        {
            Debug.LogError("Escribe el nombre de la sesión.");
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

        Vector2 mouseDelta = InputManager.Instance.GetMouseDelta();
        Vector2 movement = InputManager.Instance.GetMoveInput();

        NetworkInfoData data = new NetworkInfoData
        {
            movementAxis = movement,
            runInputPressed = InputManager.Instance.WasRunInputPressed(),
            movingBackwards = movement.y < 0f,
            movingOnXAxis = Mathf.Abs(movement.x) > 0.01f,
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
            runner.SetPlayerObject(player, playerObject);
        }

        onPlayerJoined?.Invoke();
    }

    public void OnPlayerLeft(
        NetworkRunner runner,
        PlayerRef player)
    {
        if (!players.TryGetValue(
            player,
            out NetworkObject playerObject))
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

    public async void ReturnToMenuAfterDelay(float seconds)
    {
        int milliseconds = Mathf.RoundToInt(seconds * 1000f);

        await Task.Delay(milliseconds);

        if (networkRunner != null &&
            !networkRunner.IsShutdown)
        {
            await networkRunner.Shutdown();
        }

        Destroy(gameObject);
        SceneManager.LoadScene(0);
    }
}