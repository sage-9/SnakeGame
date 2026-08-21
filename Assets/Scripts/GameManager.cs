using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameState gameState;

    [SerializeField] private float maxTime;
    bool _isPaused;
    private float _currentTime;
    
    void SwitchState(GameState newState)
    {
        switch (newState)
        {
            case GameState.PrePlay:
            {
                //Initialise Timer
                //Initialise Player Score
                //Spawn Players
                //wait for Start Input
                _currentTime = maxTime;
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
    }
    
    void RunTimer()
    {
        if (!_isPaused)
        {
            _currentTime -= Time.deltaTime;
        }
    }
}

public enum GameState
{
    PrePlay,
    Play,
    Pause,
    End,
}

