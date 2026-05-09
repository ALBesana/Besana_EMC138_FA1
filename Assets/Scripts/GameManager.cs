using Photon.Pun;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject playerPrefab;

    void Start()
    {
        Vector3 spawnPosition = new Vector3(
            Random.Range(-4, 4),
            2,
            Random.Range(-4, 4)
        );

        PhotonNetwork.Instantiate(
            playerPrefab.name,
            spawnPosition,
            Quaternion.identity
        );
    }
}