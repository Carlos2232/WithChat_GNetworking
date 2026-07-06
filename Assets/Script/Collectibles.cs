using UnityEngine;
using Unity.Netcode;

public class Collectibles : NetworkBehaviour
{
    [SerializeField] private int points = 5;

    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer)
        {
            return;
        }

        if (other.CompareTag("Player"))
        {
            Debug.Log("Collected!");

            NetworkPlayerScore playerScore =
                other.GetComponent<NetworkPlayerScore>();

            if (playerScore != null)
            {
                playerScore.AddScore(points);
            }

            NetworkObject.Despawn();
        }
    }
}