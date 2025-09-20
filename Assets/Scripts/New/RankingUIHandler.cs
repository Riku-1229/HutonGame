using System.Collections.Generic;
using UnityEngine;
using TMPro; // Use this if you are using TextMeshPro
using System.Text;

public class RankingUIHandler : MonoBehaviour
{
    // Assign your TextMeshProUGUI components in the Inspector
    public TextMeshProUGUI rankingText;

    void Start()
    {
        // Display the ranking when the scene starts
        DisplayRanking();
    }

    public void DisplayRanking()
    {
        // Get the list of scores from the static RankingManager
        List<float> scores = RankingManager.GetRanking();

        // Check if the list is empty
        if (scores.Count == 0)
        {
            rankingText.text = "No high scores yet!";
            return;
        }

        // Build the ranking string
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("--- Ranking ---");

        for (int i = 0; i < scores.Count; i++)
        {
            // Format the string as "Rank. Score"
            sb.AppendLine($"{i + 1}. {scores[i]:F2}m");
        }

        // Update the UI Text component
        rankingText.text = sb.ToString();
    }
}