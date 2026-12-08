using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    public static GameUI Instance;

    [Header("UI")]
    [SerializeField] private TMP_Text killText;
    [SerializeField] private TMP_Text winnerText;
    [SerializeField] private TMP_Text causaMuerteText;
    [SerializeField] private TMP_Text eliminacionesText;
    [SerializeField] private TMP_Text victoriasText;
    [SerializeField] private TMP_Text scoreboardText;

    [SerializeField] private GameObject scoreboardPanel;
    [SerializeField] private GameObject resultPanel;

    [SerializeField] private Slider healthBar;
    [SerializeField] private TMP_Text healthText;

    [SerializeField] private GameObject healthHUD;
    [SerializeField] private GameObject waitingForPlayerPanel;

    [Header("Settings")]
    [SerializeField] private float killMessageDuration = 3f;

    private float killTimer;

    private void Awake()
    {
        Instance = this;

        if (killText != null)
        {
            killText.text = "";
        }

        if (winnerText != null)
        {
            winnerText.text = "";
        }
    }

    private void Update()
    {
        if (killTimer <= 0f)
        {
            return;
        }

        killTimer -= Time.deltaTime;

        if (killTimer <= 0f &&
            killText != null)
        {
            killText.text = "";
        }
    }

    public void ShowKill(string message)
    {
        if (killText == null)
        {
            return;
        }

        killText.text = message;
        killTimer = killMessageDuration;
    }

    public void ShowWinner(string message)
    {
        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
        }

        if (winnerText != null)
        {
            winnerText.text = message;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ShowResultDetails(string causa)
    {
        if (causaMuerteText != null)
        {
            causaMuerteText.text = "Causa: " + causa;
        }

        if (eliminacionesText != null)
        {
            eliminacionesText.text =
                "Eliminaciones acumuladas: " +
                PlayFabManager.Eliminaciones;
        }

        if (victoriasText != null)
        {
            victoriasText.text =
                "Victorias acumuladas: " +
                PlayFabManager.Victorias;
        }
    }

    public void ShowHealthHUD()
    {
        if (healthHUD != null)
        {
            healthHUD.SetActive(true);
        }
    }

    public void UpdateHealth(
        int currentHealth,
        int maxHealth)
    {
        if (healthBar != null)
        {
            healthBar.value =
                (float)currentHealth / maxHealth;
        }

        if (healthText != null)
        {
            healthText.text =
                currentHealth + " / " + maxHealth;
        }
    }

    public void SetWaitingForPlayer(bool isWaiting)
    {
        if (waitingForPlayerPanel != null)
        {
            waitingForPlayerPanel.SetActive(isWaiting);
        }
    }

    public void UpdateScoreboard(string textoMarcador)
    {
        if (scoreboardText != null)
        {
            scoreboardText.text = textoMarcador;
        }
    }

    public void SetScoreboardVisible(bool visible)
    {
        if (scoreboardPanel != null)
        {
            scoreboardPanel.SetActive(visible);
        }
    }

    public void RegresarAlMenu()
    {
        PhotonManager photonManager =
            FindFirstObjectByType<PhotonManager>();

        if (photonManager != null)
        {
            photonManager.ReturnToGameMenu();
        }
    }

    public void SalirDelJuego()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}