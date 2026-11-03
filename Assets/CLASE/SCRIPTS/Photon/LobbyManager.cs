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

        if (PhotonManager.sessionList.Count == 0)
        {
            noSessionsFoundMsg.SetActive(true);
        }
        else
        {
            noSessionsFoundMsg.SetActive(false);

            for (int i = 0; i < PhotonManager.sessionList.Count; i++)
            {
                GameObject session = Instantiate(sessionPrefab, viewportContent);

                ServerDataStruct serverData = new ServerDataStruct();

                serverData.serverName = PhotonManager.sessionList[i].Name;
                serverData.currentPlayers = PhotonManager.sessionList[i].PlayerCount;
                serverData.maxPlayers = PhotonManager.sessionList[i].MaxPlayers;

                session.GetComponent<SessionEntry>().SetInfo(serverData);
            }
        }
    }
}