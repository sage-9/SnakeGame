using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ScoreUISpawner : MonoBehaviour
{
    [SerializeField] private GameObject UiPrefab;
    void Start()
    {
        PlayerInputManager.instance.onPlayerJoined += SpawnPlayerScoreUi;
    }

   void SpawnPlayerScoreUi(PlayerInput playerInput)
    {
        //SpawnUi Object
        GameObject scoreUi = Instantiate(UiPrefab,transform);
        //assign player reference
        scoreUi.GetComponent<ScoreUI>().scoreReference = playerInput.gameObject.GetComponent<ScoreHandler>();
    }
}
