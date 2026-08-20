using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
public class SnakeManager : MonoBehaviour
{
    public int speed;
    public float bodyPartSpeed;
    public float rotateSpeed;
    public float gap;
    public GameObject snakeBodyPrefab;
    public List<GameObject> snakeBody;
    public List<Vector3> positionHistory;
    float _horizontalInput;
    public static event Action<GameObject> EatFruit;


    void Awake()
    {
        GrowSnake();
        GrowSnake();
        GrowSnake();
        positionHistory.Add(transform.position);        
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

    public void GrowSnakeInput(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            GrowSnake();                        
        }       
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
    void GrowSnake()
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

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Fruit"))
        {
            EatFruit?.Invoke(other.gameObject);
            GrowSnake();
        }
    }

}


