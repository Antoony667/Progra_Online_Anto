using TMPro;
using UnityEngine;

public class ErrorUI : MonoBehaviour
{
    public static ErrorUI Instance;

    [SerializeField] private GameObject errorPanel;
    [SerializeField] private TMP_Text errorMessage;

    private void Awake()
    {
        Instance = this;
        errorPanel.SetActive(false);
    }
    private void Update()
    {
        if (errorPanel.activeSelf &&
            (Input.anyKeyDown || Input.GetMouseButtonDown(0)))
        {
            HideError();
        }
    }

    public void ShowError(string message)
    {
        errorMessage.text = message;
        errorPanel.SetActive(true);
    }

    public void HideError()
    {
        errorPanel.SetActive(false);
    }
}