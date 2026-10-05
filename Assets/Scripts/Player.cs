using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private ScoreHandler scoreHandler;
    private SnakeManager snakeManager;
    private PlayerInput playerInput;
    public static event Action OnPauseInput;
    private void Awake()
    {
        snakeManager = GetComponent<SnakeManager>();
        scoreHandler = GetComponent<ScoreHandler>();
    }

    void Start()
    {
        Fruit.OnEatFruit+=OnEatFruit; 
    } 

    public void PauseOrPlay(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnPauseInput?.Invoke();
        }
    }  

    
    void OnEatFruit(GameObject player)
    {
        if(player != gameObject ) return;
        snakeManager.GrowSnake();
        scoreHandler.AddScore();
    }

    void OnDisable()
    {
        Fruit.OnEatFruit-=OnEatFruit;        
    }

}