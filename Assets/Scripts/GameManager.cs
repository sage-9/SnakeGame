using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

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
    
    void Awake()
    {        
        if (Instance == null) Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    void Start()
    {
        InputHandler.OnConfirmInput += SwitchToInitialiseState;
        Player.OnPauseInput += SwitchStateToPauseOrPlay;
        SwitchState(GameState.Lobby);

    }

    void Update()
    {
        RunTimer();        
    }
    void SwitchState(GameState newState)
    {
        switch (newState)
        {
            case GameState.Lobby:
            {
                //Enable UiControls   
                snakeStats.speed = 0;
                //Show Lobby UI
                //wait for players to join  
                break;
            }
            case GameState.Initialise:
            {
                //close Lobby - handled by PlayerManager
                //Initialise Timer
                CurrentTime = maxTime;
                //Initialise Player Score - handled by ScoreHandler
                //wait for Start Input
                StartCoroutine(StartGameAfterDelay(1f));                             
                break;
            }
            case GameState.Play:
            {
                //Start Timer - handled by RunTimer()
                //Enable Player Controls -- handled by Player.cs
                snakeStats.speed = snakeStats.DefaultSpeed;
                snakeStats.rotateSpeed = snakeStats.DefaultRotateSpeed;
                snakeStats.bodyPartSpeed = snakeStats.DefaultBodyPartSpeed;                
                break;
            }
            case GameState.Pause:
            {
                snakeStats.speed = 0;
                snakeStats.rotateSpeed = 0;
                snakeStats.bodyPartSpeed = 0;
                //Disable Player Controls -- handled by Player.cs
                //Show Pause UI
                break;
            }
            case GameState.End:
            {
                //Disable Player Controls -- handled by Player.cs
                snakeStats.speed = 0;
                snakeStats.rotateSpeed = 0;
                snakeStats.bodyPartSpeed = 0;
                //Show End Game UI
                
                break;
            }
        }
        GameState = newState; 
        Debug.Log($"Game State changed to: {_gameState}");      
    }

    void SwitchToInitialiseState()
    {
        if (GameState == GameState.Lobby)
        {
            SwitchState(GameState.Initialise);
        }
    }
    private void SwitchStateToPauseOrPlay()
    {
        if (GameState == GameState.Play)
        {
            SwitchState(GameState.Pause);
        }
        else if (GameState == GameState.Pause)
        {
            SwitchState(GameState.Play);
        }
    }
    IEnumerator StartGameAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SwitchState(GameState.Play);
    }
    void RunTimer()
    {
        if (GameState == GameState.Play)
        {
            CurrentTime -= Time.deltaTime;
            if (CurrentTime <= 0)
            {
                SwitchState(GameState.End);
            }
        }
    }

    void OnDisable()
    {
        InputHandler.OnConfirmInput -= SwitchToInitialiseState;   
        Player.OnPauseInput -= SwitchStateToPauseOrPlay;  
    }

}



