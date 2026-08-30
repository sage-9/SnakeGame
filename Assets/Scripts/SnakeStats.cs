using UnityEngine;

[CreateAssetMenu(fileName = "SnakeStats", menuName = "Scriptable Objects/SnakeStats")]
public class SnakeStats : ScriptableObject
{
    [SerializeField] public int speed;
    [SerializeField] public float bodyPartSpeed;
    [SerializeField] public float rotateSpeed;
    [SerializeField] public float gap;
    [SerializeField] public GameObject snakeBodyPrefab;
}
