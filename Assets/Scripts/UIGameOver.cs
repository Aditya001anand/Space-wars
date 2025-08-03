using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIGameOver : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    ScoreKeeper scorekeeper;

    void Awake()
    {
        scorekeeper = FindObjectOfType<ScoreKeeper>();
    }

    IEnumerator Start()
    {
        yield return null;

        if (scorekeeper == null)
        {
            Debug.LogWarning("ScoreKeeper not found after scene load.");
            yield break;
        }

        scoreText.text = scorekeeper.GetCurrentScore().ToString();
    }
}
