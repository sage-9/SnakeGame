using System;
using TMPro;
using UnityEngine;

public class ScoreHandler : MonoBehaviour
{
    private int _score;
    private int Score
    {
        get => _score;
        set
        {
            _score = value;
            scoreText.text = $"Score: {_score}";
        }
    }

    [SerializeField] private int scoreIncrement = 3;
    [SerializeField] private TMP_Text scoreText;


    void Awake()
    {
        scoreText.text = $"Score: {Score}";
    }
    void Start()
    {
        FruitSpawner.AddScore += AddScore;
    }

    void AddScore()
    {
        Score += scoreIncrement;
    }

    private void OnDisable()
    {
        FruitSpawner.AddScore -= AddScore;
    }
}
