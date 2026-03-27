using System;
using TMPro;
using UnityEngine;

public class LeaderboardEntry : MonoBehaviour
{
    [SerializeField] private TMP_Text entryText;
    [SerializeField] private TMP_Text scoreText;

    public void SetData(string entryName, float entryScore)
    {
        Debug.Log("Setting data on entry");
        entryText.text = entryName;
        scoreText.text = Math.Round(entryScore).ToString();
    }
}
