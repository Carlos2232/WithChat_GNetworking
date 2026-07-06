using Unity.Netcode;
using UnityEngine;

public class NetworkPlayerScore : NetworkBehaviour
{
    public NetworkVariable<int> score =
        new NetworkVariable<int>();

    public void AddScore(int amount)
    {
        if (!IsServer)
        {
            return;
        }

        score.Value += amount;
    }
}