using UnityEngine;
using Unity.Netcode;

public class CoinSpawner : NetworkBehaviour
{
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private int coinCount = 20;

    [SerializeField] private float minX = -100f;
    [SerializeField] private float maxX = 100f;

    [SerializeField] private float minZ = -100f;
    [SerializeField] private float maxZ = 100f;

    public override void OnNetworkSpawn()
    {
        if (!IsServer)
        {
            return;
        }

        for (int i = 0; i < coinCount; i++)
        {
            SpawnCoin();
        }
    }

    private void SpawnCoin()
    {
        Vector3 randomPosition = new Vector3(
            Random.Range(minX, maxX),
            0.5f,
            Random.Range(minZ, maxZ)
        );

        GameObject coin = Instantiate(
            coinPrefab,
            randomPosition,
            Quaternion.identity
        );

        coin.GetComponent<NetworkObject>().Spawn();
    }
}