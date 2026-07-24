using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class SnakeManager : MonoBehaviour
{
    public int speed;
    public float rotateSpeed;

    public GameObject snakeBodyPrefab;

    public List<GameObject> snakeBody;
    public List<Vector3> PositionHistory;

    float _horizontalInput;
    

    void Update()
    {
    
        transform.position += transform.up * speed * Time.deltaTime;
        transform.Rotate(Vector3.back *_horizontalInput * rotateSpeed * Time.deltaTime);
        PositionHistory.Insert(0,transform.position);
    }

    public void GetInput(InputAction.CallbackContext ctx)
    {
        _horizontalInput=ctx.ReadValue<float>();    
    }

    public void GrowSnake(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            var bodypart = Instantiate(snakeBodyPrefab,transform.position,transform.rotation);
            snakeBody.Add(bodypart);            
        }       
    }

    void SnakeFollow()
    {
        
        
    }


}
