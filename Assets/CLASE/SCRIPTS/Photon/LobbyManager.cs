using Fusion;
using System.Collections.Generic;
using UnityEngine;

public class LobbyManager : MonoBehaviour
{
    [SerializeField] private GameObject noSessionsFoundMsg;
    [SerializeField] private GameObject sessionPrefab;
    [SerializeField] private Transform viewportContent;

    private void OnEnable()
    {
        PhotonManager.onSessionListUpdated += OnSessionListUpdated;

        OnSessionListUpdated();
    }

    private void OnDisable()
    {
        PhotonManager.onSessionListUpdated -= OnSessionListUpdated;
    }

    public void OnSessionListUpdated()
    {
        foreach (Transform child in viewportContent)
        {
            Destroy(child.gameObject);
        }

        int salasDisponibles = 0;

        for (int i = 0; i < PhotonManager.sessionList.Count; i++)
        {
            SessionInfo sala = PhotonManager.sessionList[i];

            bool tieneEspacio =
                sala.PlayerCount < sala.MaxPlayers;

            if (!sala.IsOpen || !tieneEspacio)
            {
                continue;
            }

            GameObject session =
                Instantiate(sessionPrefab, viewportContent);

            ServerDataStruct serverData = new ServerDataStruct();

            serverData.serverName = sala.Name;
            serverData.currentPlayers = sala.PlayerCount;
            serverData.maxPlayers = sala.MaxPlayers;

            session.GetComponent<SessionEntry>()
                .SetInfo(serverData);

            salasDisponibles++;
        }

        noSessionsFoundMsg.SetActive(salasDisponibles == 0);
    }
}