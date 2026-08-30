using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private ScoreHandler scoreHandler;
    [SerializeField] private SnakeManager snakeManager;
    private void Awake()
    {
        snakeManager = GetComponent<SnakeManager>();
        scoreHandler = GetComponent<ScoreHandler>();
    }

    void Start()
    {
        Fruit.OnEatFruit+=OnEatFruit;      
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
    