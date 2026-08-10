using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject fruitPrefab;
    public Transform[] Bounds = new Transform[2];
    public float safetyRadius;
    Vector2 _fruitPos;
    List<GameObject> _fruitList = new List<GameObject>();
    int _availableFruits;

    void Awake()
    {
        PopulateList(); 
        InvokeRepeating("SpawnFruit",5,3);       
    }

    void Start()
    {
        SnakeManager.eatFruit+=DeactivateFruit;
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
        float horizontalRange = Mathf.Abs(Bounds[0].position.x - Bounds[1].position.x);
        float verticalRange = Mathf.Abs(Bounds[0].position.y - Bounds[1].position.y);

        float xPos = Random.Range(0,horizontalRange);
        float yPos =Random.Range(0,verticalRange);

        _fruitPos = new Vector2(xPos+Bounds[0].position.x,yPos+Bounds[1].position.y);
    }

    bool CheckIsValidPos(Vector2 Pos)
    {
        return Physics2D.OverlapCircle(Pos,safetyRadius);      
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

}

