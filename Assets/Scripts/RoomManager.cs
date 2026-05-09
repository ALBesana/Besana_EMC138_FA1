using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoomManager : MonoBehaviourPunCallbacks
{
    public TMP_Text roomNameText;
    public TMP_Text playerCountText;

    public Transform playerListParent;
    public GameObject playerItemPrefab;

    public Button startGameButton;
    public Button leaveRoomButton;

    void Start()
    {
        roomNameText.text = "Room: " + PhotonNetwork.CurrentRoom.Name;

        RefreshPlayerList();

        // Only host can start game
        startGameButton.gameObject.SetActive(PhotonNetwork.IsMasterClient);

        startGameButton.onClick.AddListener(StartGame);
        leaveRoomButton.onClick.AddListener(LeaveRoom);
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        RefreshPlayerList();

        // Update host controls if master changes
        startGameButton.gameObject.SetActive(PhotonNetwork.IsMasterClient);
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        RefreshPlayerList();

        startGameButton.gameObject.SetActive(PhotonNetwork.IsMasterClient);
    }

    void RefreshPlayerList()
    {
        // Clear old list
        foreach (Transform child in playerListParent)
        {
            Destroy(child.gameObject);
        }

        // Create new list
        foreach (Player player in PhotonNetwork.PlayerList)
        {
            GameObject item = Instantiate(playerItemPrefab, playerListParent);

            TMP_Text text = item.GetComponent<TMP_Text>();

            text.text = player.NickName;
        }

        playerCountText.text =
            "Players: " +
            PhotonNetwork.PlayerList.Length +
            "/4";
    }

    public void StartGame()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        PhotonNetwork.LoadLevel("GameScene");
    }

    public void LeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
    }

    public override void OnLeftRoom()
    {
        PhotonNetwork.LoadLevel("LobbyScene");
    }
}