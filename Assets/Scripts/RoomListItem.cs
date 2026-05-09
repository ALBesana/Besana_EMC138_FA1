using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoomListItem : MonoBehaviour
{
    public TMP_Text roomText;
    public Button joinButton;

    private string roomName;

    public PhotonLobbyManager lobbyManager;

    public void SetRoom(string name, int players, int maxPlayers)
    {
        roomName = name;
        roomText.text = name + " (" + players + "/" + maxPlayers + ")";
    }

    void Start()
    {
        joinButton.onClick.AddListener(() =>
        {
            lobbyManager.JoinListedRoom(roomName);
        });
    }
}