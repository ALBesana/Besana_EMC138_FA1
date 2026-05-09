using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;

public class PhotonLobbyManager : MonoBehaviourPunCallbacks
{
    public TMP_InputField playerNameInput;
    public TMP_InputField roomNameInput;
    public TMP_Text statusText;
    public Transform roomListParent;
    public GameObject roomItemPrefab;

    private readonly Dictionary<string, GameObject> roomItems = new();

    void Start()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
        statusText.text = "Disconnected";
    }

    public void ConnectPlayer()
    {
        if (PhotonNetwork.IsConnected)
        {
            statusText.text = "Already connected.";
            return;
        }

        if (string.IsNullOrWhiteSpace(playerNameInput.text))
        {
            statusText.text = "Enter player name.";
            return;
        }

        PhotonNetwork.NickName = playerNameInput.text.Trim();
        statusText.text = "Connecting...";
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        statusText.text = "Connected. Joining lobby...";
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        statusText.text = "Joined lobby.";
    }

    public void CreateRoom()
    {
        if (!PhotonNetwork.InLobby)
        {
            statusText.text = "Join lobby first.";
            return;
        }

        if (string.IsNullOrWhiteSpace(roomNameInput.text))
        {
            statusText.text = "Enter room name.";
            return;
        }

        RoomOptions options = new RoomOptions();
        options.MaxPlayers = 4;
        options.IsVisible = true;
        options.IsOpen = true;

        PhotonNetwork.CreateRoom(roomNameInput.text.Trim(), options);

        statusText.text = "Creating room...";
    }

    public override void OnCreatedRoom()
    {
        statusText.text = "Room created.";
    }

    public override void OnJoinedRoom()
    {
        PhotonNetwork.LoadLevel("RoomScene");
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        statusText.text = "Create failed.";
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        statusText.text = "Join failed.";
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        foreach (RoomInfo room in roomList)
        {
            if (room.RemovedFromList)
            {
                if (roomItems.TryGetValue(room.Name, out GameObject oldItem))
                {
                    Destroy(oldItem);
                    roomItems.Remove(room.Name);
                }
                continue;
            }

            if (roomItems.ContainsKey(room.Name))
            {
                roomItems[room.Name].GetComponent<RoomListItem>()
                    .SetRoom(room.Name, room.PlayerCount, room.MaxPlayers);
            }
            else
            {
                Debug.Log("ROOM ITEM SPAWNED");
                GameObject item = Instantiate(roomItemPrefab, roomListParent);
                RoomListItem listItem = item.GetComponent<RoomListItem>();
                listItem.SetRoom(room.Name, room.PlayerCount, room.MaxPlayers);
                listItem.lobbyManager = this;
                roomItems.Add(room.Name, item);
            }
        }
    }

    public void JoinListedRoom(string roomName)
    {
        PhotonNetwork.JoinRoom(roomName);
        statusText.text = "Joining " + roomName + "...";
    }
}