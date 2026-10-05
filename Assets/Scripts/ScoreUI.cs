using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;
    public ScoreHandler scoreReference;
    private int _score;

    void Start()
    {
        ScoreHandler.OnScoreChanged+=UpdateScoreUI; 
    }

    void UpdateScoreUI()
    {
        _score= scoreReference.Score;
        
        scoreText.text = $"Score: {_score}";
    }

    void OnDisable()
    {
        ScoreHandler.OnScoreChanged-=UpdateScoreUI;        
    }  
}
