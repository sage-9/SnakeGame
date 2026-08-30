using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private GameState _gameState;
    public GameState GameState
    {
        get => _gameState;
        set
        {
            _gameState = value;
            OnGameStateChanged?.Invoke(_gameState);
        }
    }

    public static event Action<float> OnTimeChanged;
    public static event Action<GameState> OnGameStateChanged;
    [SerializeField] private float maxTime;
    [SerializeField] private SnakeStats snakeStats;

    bool _isPaused;
    private float _currentTime;
    public float CurrentTime
    {
        get => _currentTime;
        set
        {
            _currentTime = value;
            OnTimeChanged?.Invoke(_currentTime);
        }
    }
    
    void SwitchState(GameState newState)
    {
        switch (newState)
        {
            case GameState.Lobby:
            {
                //Show Lobby UI
                //wait for players to join
                break;
            }
            case GameState.Initialise:
            {
                //Initialise Timer
                _currentTime = maxTime;
                //Initialise Player Score
                //stop Players from Joining
                //wait for Start Input
                
                break;
            }
            case GameState.Play:
            {
                
                break;
            }
            case GameState.Pause:
            {
                break;
            }
            case GameState.End:
            {
                break;
            }
        }
        _gameState = newState;       
    }
    void RunTimer()
    {
        if (_gameState == GameState.Play)
        {
            _currentTime -= Time.deltaTime;
            if (_currentTime <= 0)
            {
                _gameState = GameState.End;
            }
        }
    }
}



