using UnityEngine;

[CreateAssetMenu(fileName = "SnakeStats", menuName = "Scriptable Objects/SnakeStats")]
public class SnakeStats : ScriptableObject
{
    [HideInInspector]
    public int speed;
    [HideInInspector]
    public float rotateSpeed;
    [HideInInspector]
    public float bodyPartSpeed;

    [SerializeField] public int DefaultSpeed = 10;
    [SerializeField] public float DefaultRotateSpeed = 300f;
    [SerializeField] public float DefaultBodyPartSpeed = 11f;
    [SerializeField] public float gap;
    [SerializeField] public GameObject snakeBodyPrefab;
}
