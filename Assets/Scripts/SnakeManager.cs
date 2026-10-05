using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
public class SnakeManager : MonoBehaviour
{   
    [SerializeField] private SnakeStats snakeStats;
    int speed => snakeStats.speed;
    float rotateSpeed => snakeStats.rotateSpeed;
    float gap => snakeStats.gap;
    GameObject snakeBodyPrefab => snakeStats.snakeBodyPrefab;
    float bodyPartSpeed => snakeStats.bodyPartSpeed;
    List<GameObject> snakeBody = new List<GameObject>();
    List<Vector3> positionHistory = new List<Vector3>();
    float _horizontalInput;

    bool isInitialised;

    void Awake()
    {
        positionHistory.Add(transform.position);        
    }

    void Start()
    {
        GameManager.OnGameStateChanged += InitialiseSnake;
    }
    

    void Update()
    {   
        MoveSnakeHead();        
        SavePositionHistory();
        SnakeFollow();
        CleanUpPositionHistory();
    }

    public void GetInput(InputAction.CallbackContext ctx)
    {
        _horizontalInput=ctx.ReadValue<float>();    
    }
    void MoveSnakeHead()
    {
        transform.position += transform.up * (speed * Time.deltaTime);
        transform.Rotate(Vector3.back * (_horizontalInput * rotateSpeed * Time.deltaTime));        
    }
    void SavePositionHistory()
    {
        if(!(Vector3.Distance(transform.position,positionHistory[0]) >= gap))return;
        positionHistory.Insert(0,transform.position);        
    }
    public void GrowSnake()
    {
        Transform part = snakeBody.Count > 0 ? snakeBody[snakeBody.Count-1].transform : transform;
        var bodyPart = Instantiate(snakeBodyPrefab,part.position,part.rotation);
        snakeBody.Add(bodyPart);        
    }
    void SnakeFollow()
    {        
        int index=0;
        foreach(var part in snakeBody)
        {
            Vector3 point = positionHistory[Mathf.Min(index+1,positionHistory.Count-1)];
            Vector3 direction = point - part.transform.position;
            part.transform.position+= direction * (bodyPartSpeed * Time.deltaTime);
            float angle = (Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg )- 90; 
            part.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            index++;
        }             
    }
    void CleanUpPositionHistory()
    {
        if(positionHistory.Count()-1 > snakeBody.Count()) positionHistory.RemoveAt(positionHistory.Count-1);
    }

    void InitialiseSnake(GameState newState)
    {
        if (newState == GameState.Play && !isInitialised)
        {
            GrowSnake();
            GrowSnake();
            GrowSnake();
            isInitialised = true;
        }
    }

    void OnDisable()
    {
        GameManager.OnGameStateChanged -= InitialiseSnake;
    }
}


