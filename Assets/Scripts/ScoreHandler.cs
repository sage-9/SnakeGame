using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ScoreHandler : MonoBehaviour
{
    public static event Action OnScoreChanged;

    private Player player;
    private int _score;

    public int Score
    {
        get => _score;
        set
        {
            _score = value;
            OnScoreChanged?.Invoke();
        }
    }

    [SerializeField] private int scoreIncrement = 3;

    void Awake()
    {
        player = GetComponent<Player>();
    }
    void Start()
    {
        GameManager.OnGameStateChanged += InitializeScore;
    }
    public void AddScore()
    {
        Score += scoreIncrement;
    }
    void InitializeScore(GameState state)
    {
        if (state == GameState.Initialise)
        {
            Score = 0;
        }
    }
    void OnDisable()
    {
        GameManager.OnGameStateChanged -= InitializeScore;
    }  
}
