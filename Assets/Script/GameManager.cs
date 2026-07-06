using TMPro;
using UnityEngine;
using Unity.Netcode;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance;

    [SerializeField] private TMP_Text timerText;

    [Header("Winner UI")]
    [SerializeField] private GameObject winnerPanel;
    [SerializeField] private TMP_Text winnerText;

    private NetworkVariable<float> gameTime =
        new NetworkVariable<float>(60f);

    private bool gameEnded = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        timerText.gameObject.SetActive(false);
        winnerPanel.SetActive(false);
    }

    public override void OnNetworkSpawn()
    {
        timerText.gameObject.SetActive(true);
    }

    private void Update()
    {
        timerText.text =
            Mathf.CeilToInt(gameTime.Value).ToString();

        if (!IsServer || gameEnded)
            return;

        gameTime.Value -= Time.deltaTime;

        if (gameTime.Value <= 0)
        {
            gameTime.Value = 0;
            EndGame();
        }
    }

    private void EndGame()
    {
        gameEnded = true;

        PlayerScore[] players =
            FindObjectsOfType<PlayerScore>();

        PlayerScore winner = null;
        int highestScore = -1;
        bool tie = false;

        foreach (PlayerScore player in players)
        {
            if (player.Score.Value > highestScore)
            {
                highestScore = player.Score.Value;
                winner = player;
                tie = false;
            }
            else if (player.Score.Value == highestScore)
            {
                tie = true;
            }
        }

        if (tie)
        {
            ShowWinnerClientRpc("GAME OVER\nIt's a Tie!");
        }
        else if (winner != null)
        {
            ShowWinnerClientRpc(
                $"GAME OVER\nPlayer {winner.OwnerClientId + 1} Wins!\nScore: {winner.Score.Value}"
            );
        }
    }

    [ClientRpc]
    private void ShowWinnerClientRpc(string winnerMessage)
    {
        winnerPanel.SetActive(true);
        winnerText.text = winnerMessage;
    }
}