using TMPro;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    public static GameUI Instance;

    [Header("UI")]
    [SerializeField] private TMP_Text killText;
    [SerializeField] private TMP_Text winnerText;

    [Header("Settings")]
    [SerializeField] private float killMessageDuration = 3f;

    private float killTimer;

    private void Awake()
    {
        Instance = this;

        if (killText != null)
            killText.text = "";

        if (winnerText != null)
            winnerText.text = "";
    }

    private void Update()
    {
        if (killTimer <= 0f)
            return;

        killTimer -= Time.deltaTime;

        if (killTimer <= 0f && killText != null)
        {
            killText.text = "";
        }
    }

    public void ShowKill(string message)
    {
        if (killText == null)
            return;

        killText.text = message;
        killTimer = killMessageDuration;
    }

    public void ShowWinner(string message)
    {
        if (winnerText == null)
            return;

        winnerText.text = message;
    }
}