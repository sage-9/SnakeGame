using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;

    void Start()
    {
        ScoreHandler.OnScoreChanged+=UpdateScoreUI; 
    }

    void UpdateScoreUI(int newScore)
    {
        scoreText.text = scoreText.text = $"Score: {newScore}";
    }
}
