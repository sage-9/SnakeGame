using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ScoreUISpawner : MonoBehaviour
{
    [SerializeField] private Transform leftContainer;
    [SerializeField] private Transform rightContainer;
    [SerializeField] private GameObject UiPrefab;
    void Start()
    {
        PlayerInputManager.instance.onPlayerJoined += SpawnPlayerScoreUi;
    }

    void SpawnPlayerScoreUi(PlayerInput playerInput)
    {
        Transform targetContainer = (playerInput.playerIndex % 2 == 1) ? leftContainer : rightContainer;
        //SpawnUi Object
        GameObject scoreUi = Instantiate(UiPrefab,targetContainer);

        //assign player reference
        scoreUi.GetComponent<ScoreUI>().scoreReference = playerInput.gameObject.GetComponent<ScoreHandler>();

        if (targetContainer == leftContainer)
        {
            scoreUi.transform.SetAsFirstSibling();
        }
    }
}
