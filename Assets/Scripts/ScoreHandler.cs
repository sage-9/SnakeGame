using System;
using TMPro;
using UnityEngine;

public class ScoreHandler : MonoBehaviour
{
    public static event Action<int> OnScoreChanged;
    private int _score;

    private int Score
    {
        get => _score;
        set
        {
            _score = value;
            OnScoreChanged?.Invoke(_score);
        }
    }

    [SerializeField] private int scoreIncrement = 3;
    public void AddScore()
    {
        Score += scoreIncrement;
    }
}
