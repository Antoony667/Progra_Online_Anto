using UnityEngine;
using TMPro;

public class SessionEntry : MonoBehaviour
{
    [SerializeField] private TMP_Text serverName;
    [SerializeField] private TMP_Text mapName;
    [SerializeField] private TMP_Text gameMode;
    [SerializeField] private TMP_Text currentPlayers;

    private string selectedSessionName;

    public void SetInfo(ServerDataStruct serverData)
    {
        selectedSessionName = serverData.serverName;

        serverName.text = serverData.serverName;

        currentPlayers.text =
            serverData.currentPlayers + " / " + serverData.maxPlayers;
    }

    public void JoinSession()
    {
        PhotonManager photonManager = FindObjectOfType<PhotonManager>();

        if (photonManager != null)
        {
            photonManager.MostrarSelectorParaUnirseASesion(
     selectedSessionName
 );
        }
    }
}