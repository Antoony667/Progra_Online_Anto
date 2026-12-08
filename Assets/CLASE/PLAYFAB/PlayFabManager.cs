using System;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;
using PlayFab;
using SimpleJSON;
using PlayFab.ClientModels;
using TMPro;
using UnityEngine;

public class PlayFabManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject loginPanel;
    [SerializeField] private GameObject createAccountPanel;

    [Header("Campos de Login")]
    [SerializeField] private TMP_InputField loginEmailInput;
    [SerializeField] private TMP_InputField loginPasswordInput;

    [Header("Campos de Registro")]
    [SerializeField] private TMP_InputField registerEmailInput;
    [SerializeField] private TMP_InputField registerUsernameInput;
    [SerializeField] private TMP_InputField registerPasswordInput;

    public static int Eliminaciones { get; private set; }
    public static int Victorias { get; private set; }
    public static string ColorPersonaje { get; private set; } = "Azul";

    private void Awake()
    {
        PlayFabSettings.TitleId = "198C84";
    }

    private void Start()
    {
        loginPanel.SetActive(false);
        createAccountPanel.SetActive(false);
    }

    public void ShowLoginPanel()
    {
        loginPanel.SetActive(true);
        createAccountPanel.SetActive(false);
    }

    public void ShowCreateAccountPanel()
    {
        loginPanel.SetActive(false);
        createAccountPanel.SetActive(true);
    }

    public async void RegisterUserInPlayFab()
    {
        string email = registerEmailInput.text.Trim();
        string username = registerUsernameInput.text.Trim();
        string password = registerPasswordInput.text;

        if (string.IsNullOrEmpty(email) ||
            string.IsNullOrEmpty(username) ||
            string.IsNullOrEmpty(password))
        {
            ErrorUI.Instance.ShowError(
                "Completa todos los campos para crear tu cuenta."
            );
            return;
        }

        try
        {
            RegisterPlayFabUserResult result =
                await RegisterUserInPlayFabTask(
                    email,
                    username,
                    password
                );

            Debug.Log(
                "Cuenta creada exitosamente: " +
                result.PlayFabId
            );

            ShowLoginPanel();
        }
        catch (Exception error)
        {
            Debug.LogException(error);

            ErrorUI.Instance.ShowError(
                "No se pudo crear la cuenta. Revisa los datos e inténtalo de nuevo."
            );
        }
    }

    private Task<RegisterPlayFabUserResult> RegisterUserInPlayFabTask(
        string email,
        string username,
        string password)
    {
        var taskResult =
            new TaskCompletionSource<RegisterPlayFabUserResult>();

        var request = new RegisterPlayFabUserRequest
        {
            Email = email,
            Username = username,
            Password = password,
            RequireBothUsernameAndEmail = true
        };

        PlayFabClientAPI.RegisterPlayFabUser(
            request,
            result => taskResult.TrySetResult(result),
            error => taskResult.TrySetException(
                new Exception(error.ErrorMessage)
            )
        );

        return taskResult.Task;
    }

    public async void LoginInPlayFab()
    {
        string email = loginEmailInput.text.Trim();
        string password = loginPasswordInput.text;

        if (string.IsNullOrEmpty(email) ||
            string.IsNullOrEmpty(password))
        {
            ErrorUI.Instance.ShowError(
                "Escribe tu correo y contraseña para iniciar sesión."
            );
            return;
        }

        try
        {
            await LoginInPlayFabTask(email, password);

            Debug.Log("Inicio de sesión exitoso.");

            await DescargarDatosJugadorTask();

            GameSession.HasLoggedIn = true;

            loginPanel.SetActive(false);
            createAccountPanel.SetActive(false);

            PhotonManager photonManager =
                FindFirstObjectByType<PhotonManager>();

            if (photonManager != null)
            {
                photonManager.ShowMenuAfterLogin();
            }
        }
        catch (Exception error)
        {
            Debug.LogException(error);

            ErrorUI.Instance.ShowError(
                "No se pudo iniciar sesión. Revisa tu correo y contraseña."
            );
        }
    }

    private Task<LoginResult> LoginInPlayFabTask(
        string email,
        string password)
    {
        var taskResult =
            new TaskCompletionSource<LoginResult>();

        var request = new LoginWithEmailAddressRequest
        {
            Email = email,
            Password = password
        };

        PlayFabClientAPI.LoginWithEmailAddress(
            request,
            result => taskResult.TrySetResult(result),
            error => taskResult.TrySetException(
                new Exception(error.ErrorMessage)
            )
        );

        return taskResult.Task;
    }

    [ContextMenu("Hola Mundo")]
    public async void HolaMundo()
    {
        try
        {
            var helloWorldTask = await CallHelloWorldTask();

            var json = JSON.Parse(
                helloWorldTask.FunctionResult.ToString()
            );

            Debug.Log(json["messageValue"]);
        }
        catch (Exception error)
        {
            Debug.Log(error);
        }
    }

    public async Task<ExecuteCloudScriptResult> CallHelloWorldTask()
    {
        var taskSource =
            new TaskCompletionSource<ExecuteCloudScriptResult>();

        var request = new ExecuteCloudScriptRequest()
        {
            FunctionName = "helloWorld",
            RevisionSelection = CloudScriptRevisionOption.Live,
            FunctionParameter = new
            {
                texto = "Perro",
                numero = 10,
                activo = true
            }
        };

        PlayFabClientAPI.ExecuteCloudScript(
            request,
            resultCallback => taskSource.SetResult(resultCallback),
            errorCallback => taskSource.SetException(
                new Exception(errorCallback.ErrorMessage)
            )
        );

        return await taskSource.Task;
    }

    private Task<ExecuteCloudScriptResult> EjecutarCloudScriptTask(
        string nombreFuncion,
        object parametros)
    {
        var taskSource =
            new TaskCompletionSource<ExecuteCloudScriptResult>();

        var request = new ExecuteCloudScriptRequest
        {
            FunctionName = nombreFuncion,
            RevisionSelection = CloudScriptRevisionOption.Live,
            FunctionParameter = parametros
        };

        PlayFabClientAPI.ExecuteCloudScript(
            request,
            resultado => taskSource.TrySetResult(resultado),
            error => taskSource.TrySetException(
                new Exception(error.ErrorMessage)
            )
        );

        return taskSource.Task;
    }

    [ContextMenu("Subir datos del jugador")]
    public async void SubirDatosJugador()
    {
        try
        {
            ExecuteCloudScriptResult resultado =
                await EjecutarCloudScriptTask(
                    "guardarDatosJugador",
                    new
                    {
                        eliminaciones = 0,
                        victorias = 0,
                        colorPersonaje = "Azul"
                    }
                );

            var json = JSON.Parse(
                resultado.FunctionResult.ToString()
            );

            Debug.Log("Datos subidos por CloudScript.");
            Debug.Log("Guardado: " + json["guardado"]);
            Debug.Log("Versión: " + json["versionDatos"]);
        }
        catch (Exception error)
        {
            Debug.LogException(error);
        }
    }

    private async Task ActualizarProgresoJugadorTask(
        bool sumarEliminacion,
        bool sumarVictoria,
        string nuevoColor)
    {
        try
        {
            ExecuteCloudScriptResult resultado =
                await EjecutarCloudScriptTask(
                    "actualizarProgresoJugador",
                    new
                    {
                        sumarEliminacion = sumarEliminacion,
                        sumarVictoria = sumarVictoria,
                        colorPersonaje = nuevoColor
                    }
                );

            var json = JSON.Parse(
                resultado.FunctionResult.ToString()
            );

            Eliminaciones = json["eliminaciones"].AsInt;
            Victorias = json["victorias"].AsInt;
            ColorPersonaje = json["colorPersonaje"].Value;

            Debug.Log("Datos actualizados por CloudScript.");
        }
        catch (Exception error)
        {
            Debug.LogException(error);
        }
    }

    public async void SumarEliminacion()
    {
        Eliminaciones++;

        await ActualizarProgresoJugadorTask(
            true,
            false,
            null
        );
    }

    public async void SumarVictoria()
    {
        Victorias++;

        await ActualizarProgresoJugadorTask(
            false,
            true,
            null
        );
    }

    public async void ElegirColorAzul()
    {
        ColorPersonaje = "Azul";

        await ActualizarProgresoJugadorTask(
            false,
            false,
            "Azul"
        );
    }

    public async void ElegirColorRojo()
    {
        ColorPersonaje = "Rojo";

        await ActualizarProgresoJugadorTask(
            false,
            false,
            "Rojo"
        );
    }

    public async void ElegirColorVerde()
    {
        ColorPersonaje = "Verde";

        await ActualizarProgresoJugadorTask(
            false,
            false,
            "Verde"
        );
    }

    private async Task DescargarDatosJugadorTask()
    {
        ExecuteCloudScriptResult resultado =
            await EjecutarCloudScriptTask(
                "obtenerDatosJugador",
                new { }
            );

        var json = JSON.Parse(
            resultado.FunctionResult.ToString()
        );

        Eliminaciones = json["eliminaciones"].AsInt;
        Victorias = json["victorias"].AsInt;
        ColorPersonaje = json["colorPersonaje"].Value;

        Debug.Log("DATOS OBTENIDOS POR CLOUDSCRIPT");
        Debug.Log("Eliminaciones: " + Eliminaciones);
        Debug.Log("Victorias: " + Victorias);
        Debug.Log("Color del personaje: " + ColorPersonaje);
    }
}