using System;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    public static event Action<GameObject> OnEatFruit;
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.GetComponent<Player>() != null)
        {
            OnEatFruit?.Invoke(other.gameObject);
            Deactivate();       
        }
    }

    void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
