using TMPro;
using UnityEngine;

public class ScoreboardUI : MonoBehaviour
{
    [SerializeField] private GameObject scoreboardPanel;
    [SerializeField] private TMP_Text scoreboardText;

    void Update()
    {
        bool showScoreboard = Input.GetKey(KeyCode.Tab);

        scoreboardPanel.SetActive(showScoreboard);

        if (!showScoreboard)
        {
            return;
        }

        PlayerScore[] players =
            FindObjectsOfType<PlayerScore>();

        string display = "";

        foreach (PlayerScore player in players)
        {
            display +=
                $"Player {player.OwnerClientId + 1} : {player.Score.Value}\n";
        }

        scoreboardText.text = display;
    }
}