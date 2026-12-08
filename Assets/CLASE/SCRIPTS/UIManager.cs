using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject serversPanel;
    [SerializeField] private GameObject createServerPanel;
    [SerializeField] private GameObject joinServerPanel;

    [Header("Messages")]
    [SerializeField] private GameObject noFoundText;

    void Start()
    {
        ShowStart();
    }

    public void ShowStart()
    {
        startPanel.SetActive(true);
        menuPanel.SetActive(false);
        serversPanel.SetActive(false);
        createServerPanel.SetActive(false);
        joinServerPanel.SetActive(false);
        noFoundText.SetActive(false);
    }

    public void ShowMenu()
    {
        startPanel.SetActive(false);
        menuPanel.SetActive(true);
        serversPanel.SetActive(false);
        createServerPanel.SetActive(false);
        joinServerPanel.SetActive(false);
        noFoundText.SetActive(false);
    }

    public void ShowServers()
    {
        menuPanel.SetActive(false);
        serversPanel.SetActive(true);
        createServerPanel.SetActive(false);
        joinServerPanel.SetActive(false);
        noFoundText.SetActive(false);
    }

    public void ShowCreateServer()
    {
        serversPanel.SetActive(false);
        createServerPanel.SetActive(true);
    }

    public void ShowJoinServer()
    {
        serversPanel.SetActive(false);
        joinServerPanel.SetActive(true);
        noFoundText.SetActive(false);
    }

    public void BackToServers()
    {
        serversPanel.SetActive(true);
        createServerPanel.SetActive(false);
        joinServerPanel.SetActive(false);
        noFoundText.SetActive(false);
    }

    public void TryJoinServer()
    {
        noFoundText.SetActive(true);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }

}