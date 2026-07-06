using UnityEngine;
using Unity.Netcode;

public class Coin : NetworkBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer)
            return;

        if (!other.CompareTag("Player"))
            return;

        PlayerScore playerScore =
            other.GetComponent<PlayerScore>();

        if (playerScore != null)
        {
            playerScore.AddScore(5);
        }

        if (NetworkObject != null && NetworkObject.IsSpawned)
        {
            NetworkObject.Despawn();
        }
    }
}