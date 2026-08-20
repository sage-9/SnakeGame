using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class FruitSpawner : MonoBehaviour
{
   public GameObject fruitPrefab;
    public Transform[] bounds = new Transform[2];
    public float safetyRadius;
    private Vector2 _fruitPos;
    private List<GameObject> _fruitList = new List<GameObject>();
    private int _availableFruits;
    
    public static event Action AddScore;

    void Awake()
    {
        PopulateList(); 
        InvokeRepeating(nameof(SpawnFruit),5,3);       
    }

    void Start()
    {
        SnakeManager.EatFruit+=DeactivateFruit;
        SnakeManager.EatFruit += o => AddScore?.Invoke();
    }
    void PopulateList()
    {
        for(int i = 0;i < 3;i++)
        {
            GameObject fruit = Instantiate(fruitPrefab,transform.position,transform.rotation);
            _fruitList.Add(fruit);
            DeactivateFruit(fruit);
        }
    }

    void ActivateFruit(GameObject fruit)
    {
        fruit.SetActive(true);
        _availableFruits-=1;       
    }
    void DeactivateFruit(GameObject fruit)
    {
        fruit.SetActive(false);
        _availableFruits+=1;
    }

    void GetRandomPos()
    {
        float horizontalRange = Mathf.Abs(bounds[0].position.x - bounds[1].position.x);
        float verticalRange = Mathf.Abs(bounds[0].position.y - bounds[1].position.y);

        float xPos = Random.Range(0,horizontalRange);
        float yPos =Random.Range(0,verticalRange);

        _fruitPos = new Vector2(xPos+bounds[0].position.x,yPos+bounds[1].position.y);
    }

    bool CheckIsValidPos(Vector2 pos)
    {
        return Physics2D.OverlapCircle(pos,safetyRadius);      
    }
    void SpawnFruit()
    {
        if(_availableFruits <= 0) return;

        do
        {
          GetRandomPos();  
        }
        while(CheckIsValidPos(_fruitPos));
        
        foreach(var fruit in _fruitList)
        {
            if(!fruit.activeSelf)
            {
                fruit.transform.position = _fruitPos;
                ActivateFruit(fruit);
                return;                
            }
        }        
    }

    private void OnDisable()
    {
        SnakeManager.EatFruit -= DeactivateFruit;
    }
}
