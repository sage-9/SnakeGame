using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class FruitSpawner : MonoBehaviour
{
    public static FruitSpawner Instance;

    public GameObject fruitPrefab;
    [SerializeField] private float horizontalRange;
    [SerializeField] private float verticalRange;
    public float safetyRadius;

    private Collider2D trigger;
    private Vector2 _fruitPos = new Vector2();
    private List<GameObject> _fruitList = new List<GameObject>();
    private int _availableFruits;
    

    void Awake()
    {
        PopulateList(); 
        InvokeRepeating(nameof(SpawnFruit),5,3);     
        trigger = GetComponent<Collider2D>();  
    }

    void Start()
    {
        Fruit.OnEatFruit+=DeactivateFruit;
    }

    void PopulateList()
    {
        for(int i = 0;i < 3;i++)
        {
            GameObject fruit = Instantiate(fruitPrefab,transform.position,transform.rotation);
            _fruitList.Add(fruit);
            fruit.SetActive(false);
            _availableFruits++;
        }
    }

    public void ActivateFruit(GameObject fruit)
    {
        fruit.SetActive(true);
        _availableFruits-=1;       
    }
    public void DeactivateFruit(GameObject Player)
    {
        _availableFruits+=1;
    }
    void GetRandomPos()
    {
        float horizontalPos = Random.Range(-horizontalRange,horizontalRange);
        float verticalPos = Random.Range(-verticalRange,verticalRange);
        _fruitPos.x = horizontalPos;
        _fruitPos.y = verticalPos;
    }

    bool CheckIsValidPos(Vector2 pos)
    {
        Collider2D hit = Physics2D.OverlapPoint(pos);
        if(hit != trigger) return false;
        return true; 
    }
    void SpawnFruit()
    {
        if(_availableFruits <= 0) return;

        do
        {
          GetRandomPos();  
        }
        while(!CheckIsValidPos(_fruitPos));
        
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

    void OnDisable()
    {
        Fruit.OnEatFruit-=DeactivateFruit;        
    }
}

