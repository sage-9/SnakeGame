using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject fruitPrefab;
    public Transform[] Bounds = new Transform[2];
    public float safetyRadius;

    Vector2 _fruitPos;

    void Awake()
    {
        InvokeRepeating("SpawnFruit",1.5f,1.0f);
    }

    void GetRandomPos()
    {
        float horizontalRange = Mathf.Abs(Bounds[0].position.x - Bounds[1].position.x);
        float verticalRange = Mathf.Abs(Bounds[0].position.y - Bounds[1].position.y);

        float xPos = Random.Range(0,horizontalRange);
        float yPos =Random.Range(0,verticalRange);

        _fruitPos = new Vector2(xPos+Bounds[0].position.x,yPos+Bounds[1].position.y);
        Debug.Log(_fruitPos.x + "," +_fruitPos.y);
    }

    void SpawnFruit()
    {
        //pick random position
        GetRandomPos();
        //Check if position is valid
         //if no pick another position
        if(Physics.CheckSphere(_fruitPos,safetyRadius)) SpawnFruit();
        else
        {
              //if yes Instantiate fruit
            Instantiate(fruitPrefab,_fruitPos,transform.rotation);
        }
        
    }
}
