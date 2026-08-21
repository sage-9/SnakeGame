using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private ScoreHandler scoreHandler;
    [SerializeField] private SnakeManager snake;
    private void Awake()
    {
        snake = GetComponent<SnakeManager>();
        scoreHandler = GetComponent<ScoreHandler>();
    }

    void Start()
    {
        Fruit.OnEatFruit+=OnEatFruit;      
    }

    void OnEatFruit(GameObject fruit)
    {
        snake.GrowSnake();
        scoreHandler.AddScore();
    }

    void OnDisable()
    {
        Fruit.OnEatFruit-=OnEatFruit;        
    }
}
    